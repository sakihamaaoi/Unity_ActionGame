using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
public HealthManager healthManager;

void Start()
{
    healthManager = GetComponent<HealthManager>();
}

void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.CompareTag("Enemy"))
    {
        if (healthManager != null)
        {
            healthManager.TakeDamage(1);
            Debug.Log("敵にぶつかった！ダメージを受けた！");
        }
        else
        {
            Debug.LogWarning("HealthManager が見つかりませんでした！");
        }
    }

    else if (collision.gameObject.CompareTag("Trap"))
    {
        if (healthManager != null)
        {
            healthManager.TakeDamage(1);
            Debug.Log("罠にぶつかった！ダメージを受けた！");
        }
        else
        {
            Debug.LogWarning("HealthManager が見つかりませんでした！");
        }
    }
}


}