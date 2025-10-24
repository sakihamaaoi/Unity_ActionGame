using UnityEngine;

public class EnemyShooter : Enemy
{
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float shootForce = 10f;
    [SerializeField] private float shootInterval = 3f;
    [SerializeField] private float homingRotateSpeed = 3.5f;

    [SerializeField] private bool isChase = false;
    [SerializeField] private bool isHoming = false;

    [Header("発射効果音設定")]
    [SerializeField] private AudioClip shootSound;                // 効果音
    [SerializeField] private float soundTriggerDistance = 5f;     // プレイヤーとの距離で鳴らす
    private AudioSource audioSource;

    private Transform player;
    private float timer;

    protected override void Start()
    {
        base.Start();

        GameObject foundPlayer = GameObject.FindWithTag("Player");
        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
        else
        {
            Debug.LogWarning("Player が見つかりません。Tag 'Player' を確認してください。");
        }

        // AudioSource取得または追加
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    protected override void Move()
    {
        if (player == null) return;

        timer += Time.deltaTime;
        if (timer >= shootInterval)
        {
            ShootAtPlayer();
            timer = 0f;
        }

        FacePlayerHorizontally();
    }

    private void ShootAtPlayer()
    {
        if (ballPrefab == null || shootPoint == null) return;

        GameObject ball = Instantiate(ballPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        // プレイヤーが近い場合のみ音を鳴らす
        if (Vector3.Distance(transform.position, player.position) <= soundTriggerDistance)
        {
            if (shootSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(shootSound);
            }
        }

        if (rb != null)
        {
            Vector3 direction;

            if (isChase && player != null)
            {
                if (isHoming)
                {
                    HomingProjectile homing = ball.AddComponent<HomingProjectile>();
                    homing.target = player;
                    homing.speed = shootForce;
                    homing.rotateSpeed = homingRotateSpeed;
                    return;
                }
                else
                {
                    direction = (player.position - shootPoint.position).normalized;
                }
            }
            else
            {
                Vector3 targetPosition = new Vector3(player.position.x, shootPoint.position.y, player.position.z);
                direction = (targetPosition - shootPoint.position).normalized;
            }

            rb.linearVelocity = direction * shootForce;
        }
    }

    private void FacePlayerHorizontally()
    {
        Vector3 toPlayer = player.position - transform.position;
        if (Mathf.Abs(toPlayer.x) > 0.01f)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = -Mathf.Sign(toPlayer.x) * Mathf.Abs(localScale.x);
            transform.localScale = localScale;
        }
    }
}

