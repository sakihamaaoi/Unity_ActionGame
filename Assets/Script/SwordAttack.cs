using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Sword collided with: " + other.name);

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Hit Enemy!");
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        // ▼▼▼ 追加部分 ▼▼▼
        else if (other.CompareTag("Trap"))
        {
            // "Trap" タグを持つオブジェクトを破壊する
            Debug.Log("Hit Trap!");
            Destroy(other.gameObject);
        }
    }
}



