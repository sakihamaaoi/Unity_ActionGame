using UnityEngine;

public class FootAttack : MonoBehaviour
{
    [Header("Enemy Detection Settings")]
    [SerializeField] private Vector3 rayOffset = new Vector3(0f, -0.3f, 0f);  // 足元基準位置
    [SerializeField] private float rayLength = 0.3f;
    [SerializeField] private float rayRadius = 0.2f;

    [Header("Bounce Settings")]
    [SerializeField] private float enemyhopPower = 3.5f;

    private Rigidbody rb;
    public AudioClip sound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 origin = transform.position + rayOffset;
        RaycastHit hit;

        // 敵検出（SphereCast）
        bool hitDetected = Physics.SphereCast(
            origin,
            rayRadius,
            Vector3.down,
            out hit,
            rayLength
        );

        if (hitDetected)
        {
            if ((hit.collider.CompareTag("Enemy")) &&
                transform.position.y > hit.collider.transform.position.y + 0.3f)
            {
                Destroy(hit.collider.gameObject);
                AudioSource.PlayClipAtPoint(sound, transform.position); // ← 効果音の再生をコメントアウト


                // 上方向に跳ねる
                Vector3 velocity = rb.linearVelocity;
                velocity.y = enemyhopPower;
                rb.linearVelocity = velocity;
            }
        }

        // デバッグ可視化用（Sceneビューで確認可能）
        Debug.DrawRay(origin, Vector3.down * rayLength, Color.yellow);
    }

    // ※必要に応じて可視化Gizmosを追加
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + rayOffset;
        Vector3 end = origin + Vector3.down * rayLength;
        Gizmos.DrawWireSphere(origin, rayRadius);
        Gizmos.DrawWireSphere(end, rayRadius);
    }
}
