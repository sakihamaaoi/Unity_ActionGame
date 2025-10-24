using UnityEngine;

public class Knife : MonoBehaviour
{
    [SerializeField] private int damage = 1;
// ナイフの速度

    //  void Update()
    // {
    //     // 前方に移動
    //     transform.Translate(Vector3.right * knifeSpeed * Time.deltaTime);
    // }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // プレイヤーにダメージを与える
            HealthManager player = other.GetComponent<HealthManager>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            
            Destroy(gameObject);
        }
    }


}
