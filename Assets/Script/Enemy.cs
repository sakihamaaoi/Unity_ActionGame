using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int maxHealth = 1; // 外部からは編集不可
    protected int currentHealth;

    // maxHealth は外部から取得はできるが、設定はできない（雑魚用）
    public int MaxHealth => maxHealth;

    // ボス専用の maxHealth セッター（Enemy では非公開）
    protected void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
    }
    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }


    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} はダメージを受けた！ 残りHP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} は倒された！");
        Destroy(gameObject);
    }

    protected virtual void Update()
    {
        Move();
    }

    protected virtual void Move()
    {
        // 子クラスで上書き
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("DeathZone"))
    {
        Destroy(gameObject); // 自分自身（敵）を破壊
    }
    }
}
