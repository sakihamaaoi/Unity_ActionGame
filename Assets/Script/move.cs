using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class QuadMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Ground Check Settings")]
    [SerializeField] private float groundCheckDistance = 0f;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private Vector3 groundCheckOffset = new Vector3(0f, -0.4f, 0f);
    [SerializeField] private float groundCheckDistanceOfst = 0.2f;  // Ray開始位置のYオフセット

    [Header("Invincibility Settings")]
    [SerializeField] private Renderer myRenderer;
    [SerializeField] private float flickerDuration = 1.3f;
    [SerializeField] private float flickerInterval = 0.055f;

    private GameManager gameOverManager; 

    public Rigidbody rb;
    public bool isGrounded = false;
    private float fixedZ;
    private Vector3 originalScale;

    private bool isDamaged = false;
    private Coroutine flickerCoroutine;
    private float flickerTotalElapsedTime;
    private float flickerElapsedTime;
    private int originalPlayerLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (myRenderer == null)
        {
            myRenderer = GetComponentInChildren<Renderer>();
        }

        originalPlayerLayer = gameObject.layer;
    }

    void Start()
    {
        originalScale = transform.localScale;
        fixedZ = transform.position.z;

        gameOverManager = FindFirstObjectByType<GameManager>();       
        rb.isKinematic = false;
        }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");

        // Z軸を固定
        Vector3 pos = transform.position;
        pos.z = fixedZ;
        transform.position = pos;

        // 移動
        rb.linearVelocity = new Vector3(horizontal * moveSpeed, rb.linearVelocity.y, 0f);

        // 向き変更（スケール反転）
        if (horizontal > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (horizontal < -0.01f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }

        // ジャンプ
        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        Vector3 origin = transform.position + groundCheckOffset + Vector3.up * groundCheckDistanceOfst;
        RaycastHit hit;

        // SphereCastで接地判定
        isGrounded = Physics.SphereCast(
            origin,
            groundCheckRadius,
            Vector3.down,
            out hit,
            groundCheckDistance + groundCheckDistanceOfst
            //, LayerMask.GetMask("Ground")  // 接地判定用レイヤーがあれば指定可能
        );

        Debug.DrawRay(origin, Vector3.down * (groundCheckDistance + groundCheckDistanceOfst), Color.green);
        Debug.Log($"isGrounded: {isGrounded}");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("DeathZone"))
        {
            
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
                rb.isKinematic = false; 
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;  
            }
            else
            {
                // マネージャーが見つからない場合のフォールバック（以前の動作）
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
            }
        }

        if (other.gameObject.CompareTag("GameClear"))
        {
            
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameClear();
                rb.isKinematic = false; 
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            else
            {
                // マネージャーが見つからない場合のフォールバック（以前の動作）
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 衝突した相手のレイヤーを取得
        int layer = collision.gameObject.layer;

        // レイヤーが"enemy"または"trap"であり、かつダメージを受けていない場合
        if ((layer == LayerMask.NameToLayer("enemy") || layer == LayerMask.NameToLayer("trap")) && !isDamaged)
        {
            StartFlicker();
        }
    }

    private void StartFlicker()
    {
        if (flickerCoroutine != null) StopCoroutine(flickerCoroutine);
        flickerCoroutine = StartCoroutine(Flicker());
    }

    private IEnumerator Flicker()
    {
        isDamaged = true;
        flickerTotalElapsedTime = 0;
        flickerElapsedTime = 0;

        // 無敵レイヤーに変更
        gameObject.layer = LayerMask.NameToLayer("IgnoreEnemy");

        while (flickerTotalElapsedTime < flickerDuration)
        {
            flickerElapsedTime += Time.deltaTime;
            flickerTotalElapsedTime += Time.deltaTime;

            if (flickerElapsedTime >= flickerInterval)
            {
                flickerElapsedTime = 0;
                myRenderer.enabled = !myRenderer.enabled;
            }

            yield return null;
        }

        // 無敵終了
        isDamaged = false;
        myRenderer.enabled = true;
        gameObject.layer = originalPlayerLayer;
        flickerCoroutine = null;
    }

    // GizmosでSphereCast範囲を可視化（Sceneビュー用）
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.cyan;

        Vector3 origin = transform.position + groundCheckOffset + Vector3.up * groundCheckDistanceOfst;
        Vector3 endPoint = origin + Vector3.down * (groundCheckDistance + groundCheckDistanceOfst);

        Gizmos.DrawWireSphere(origin, groundCheckRadius);
        Gizmos.DrawWireSphere(endPoint, groundCheckRadius);

        Gizmos.DrawLine(origin + Vector3.right * groundCheckRadius, endPoint + Vector3.right * groundCheckRadius);
        Gizmos.DrawLine(origin - Vector3.right * groundCheckRadius, endPoint - Vector3.right * groundCheckRadius);
        Gizmos.DrawLine(origin + Vector3.forward * groundCheckRadius, endPoint + Vector3.forward * groundCheckRadius);
        Gizmos.DrawLine(origin - Vector3.forward * groundCheckRadius, endPoint - Vector3.forward * groundCheckRadius);
    }
}
