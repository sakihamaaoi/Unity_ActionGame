using UnityEngine;

public class DashingSlimeEnemy : SlimeEnemy
{
    [SerializeField] private float dashSpeed = 3f;
    [SerializeField] private float dashDuration = 2f;
    [SerializeField] private float dashTriggerDistance = 3f;

    private Transform player;
    private float dashTimer = 0f;
    private bool isDashing = false;

    protected override void Start()
    {
        base.Start();

        // プレイヤー自動取得
        GameObject foundPlayer = GameObject.FindWithTag("Player");
        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
    }

    protected override void Move()
    {
        // 壁検出（SlimeEnemy.csのロジックをコピー）
        Vector3 rayDirection = Vector3.left * direction;
        Ray ray = new Ray(transform.position, rayDirection);

        if (Physics.Raycast(ray, wallCheckDistance, LayerMask.GetMask("Default", "Ground","enemy","kabe")))
        {
            direction *= -1f;

            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }

        // プレイヤーがいないなら通常移動
        if (player == null)
        {
            transform.Translate(Vector3.left * direction * moveSpeed * Time.deltaTime);
            return;
        }

        // プレイヤーとの距離と向きチェック
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        float playerDirection = Mathf.Sign(player.position.x - transform.position.x);

        // 向いてる方向にプレイヤーがいる場合のみダッシュ開始
        if (!isDashing && distanceToPlayer <= dashTriggerDistance && playerDirection == -direction)
        {
            isDashing = true;
            dashTimer = dashDuration;
        }

        // ダッシュ中かどうかを管理
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }

        // 現在の移動速度を適用
        float currentSpeed = isDashing ? dashSpeed : moveSpeed;
        transform.Translate(Vector3.left * direction * currentSpeed * Time.deltaTime);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        // ダッシュ範囲の表示
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, dashTriggerDistance);
    }
}
