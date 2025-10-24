using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int maxHealth = 5; // 最大体力（回数制）
    private int currentHealth;

    // ゲームオーバーマネージャーへの参照を追加
    private GameManager gameOverManager;
    public GameObject playerControllerObject; // プレイヤーの操作スクリプトがついているオブジェクト

    void Start()
    {
        currentHealth = maxHealth;

        gameOverManager = FindFirstObjectByType<GameManager>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
{
    Debug.Log("キャラクターは死亡しました");

    // プレイヤー操作スクリプトを無効にする
    if (playerControllerObject != null)
    {
        var mover = playerControllerObject.GetComponent<QuadMover>();
        if (mover != null)
        {
            mover.enabled = false;
        }

        var rb = playerControllerObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false; // ← これを最初に
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;  // ← 最後に物理停止
        }
    }
    // ゲームオーバー画面を表示し、時間を停止する処理を呼び出す 
    if (gameOverManager != null)
    {
        gameOverManager.ShowGameOver();
    }
}

    


    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
