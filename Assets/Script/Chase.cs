using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ChasingEnemy : Enemy
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stopDistance = 1.5f;

    private Rigidbody rb;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();

        // プレイヤー自動検出
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        // 回転しないように固定（重力だけ受ける）
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = true;            
        rb.isKinematic = false;          
    }

    protected override void Move()
    {
        if (player == null) return;

        Vector3 currentPosition = transform.position;
        Vector3 targetPosition = new Vector3(player.position.x, currentPosition.y, player.position.z);
        Vector3 direction = (targetPosition - currentPosition).normalized;
        float distance = Vector3.Distance(currentPosition, targetPosition);

        if (distance > stopDistance)
        {
            Vector3 velocity = direction * speed;
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z); // Y方向は重力に任せる
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); // 水平停止、Yは重力継続
        }

        // プレイヤーの方向を向く（2.5D 横方向のみ反転）
        FacePlayerHorizontally();
    }

        
    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

       
    /// <summary>
    /// プレイヤーの方向にY軸回転だけで向きを変える（2.5D用）
    /// </summary>
    private void FacePlayerHorizontally()
    {
        Vector3 toPlayer = player.position - transform.position;

        // プレイヤーが右にいれば右を向き、左にいれば左を向く（スケールで反転）
        if (Mathf.Abs(toPlayer.x) > 0.01f)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = -Mathf.Sign(toPlayer.x) * Mathf.Abs(localScale.x);
            transform.localScale = localScale;
        }
    }

}
