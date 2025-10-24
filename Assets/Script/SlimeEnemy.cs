using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SlimeEnemy : Enemy
{
    [Header("Movement Settings")]
    [SerializeField] protected float moveSpeed = 1f;
    [SerializeField] protected float wallCheckDistance = 0.5f;

    [Header("Fall Prevention Settings")]
    [SerializeField] private bool avoidFalling = false; 
    [SerializeField] private Vector3 groundCheckOffset = new Vector3(0.3f, 0f, 0f); // 崖判定のオフセット
    [SerializeField] private float groundCheckDistance = 0.7f; // 地面までのRay距離

    protected float direction = 1f; // 1=右, -1=左
    protected Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    protected override void Start()
    {
        base.Start();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = true;
        rb.isKinematic = false;
    }

    protected override void Move()
    {
        Vector3 rayDirection = Vector3.left * direction;
        Ray wallRay = new Ray(transform.position, rayDirection);

        if (Physics.Raycast(wallRay, wallCheckDistance, LayerMask.GetMask("Default", "Ground", "enemy","IgnorePlayer")))
        {
            FlipDirection();
        }

        // 崖検出（足元前方にRayを下に出す）
        if (avoidFalling)
        {
            Vector3 groundRayOrigin = transform.position + Vector3.right * -direction * groundCheckOffset.x;
            groundRayOrigin.y += 0.1f; // 少し持ち上げてRay開始位置を調整
            Ray groundRay = new Ray(groundRayOrigin, Vector3.down);

            if (!Physics.Raycast(groundRay, groundCheckDistance))
            {
                FlipDirection();
            }
        }

        // 移動処理
        Vector3 velocity = rb.linearVelocity;
        velocity.x = -direction * moveSpeed;
        rb.linearVelocity = velocity;
    }

    protected void FlipDirection()
    {
        direction *= -1f;

        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 wallRayDirection = Vector3.left * direction;
        Gizmos.DrawRay(transform.position, wallRayDirection * wallCheckDistance);

        if (avoidFalling)
        {
            Gizmos.color = Color.blue;
            Vector3 groundRayOrigin = transform.position + Vector3.right * -direction * groundCheckOffset.x;
            groundRayOrigin.y += 0.1f;
            Gizmos.DrawRay(groundRayOrigin, Vector3.down * groundCheckDistance);
        }
    }
}
