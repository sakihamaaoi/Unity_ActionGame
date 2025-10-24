using UnityEngine;

public class PlayerHitTrigger : MonoBehaviour
{
    public float damageCooldown = 0.5f; 
    private float lastDamageTime = -999f;
    private PlayerState playerState; // PlayerStateへの参照

    private void Start()
    {
        // ルートオブジェクトが持っているPlayerStateを取得
        playerState = transform.root.GetComponent<PlayerState>();
    }

    private void OnTriggerEnter(Collider other)
    {
        
        // 攻撃中でなく、かつクールダウンが終わっている場合
        if (!playerState.isAttacking && Time.time - lastDamageTime > damageCooldown)
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Trap"))
            {
                HealthManager hm = transform.root.GetComponent<HealthManager>();
                if (hm != null)
                {
                    hm.TakeDamage(1);
                    lastDamageTime = Time.time;
                }
            }
        }
    }
}
