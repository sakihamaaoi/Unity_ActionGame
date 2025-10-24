using UnityEngine;

public class Projectile : MonoBehaviour
{   
    [SerializeField] private bool isFloor = true; // ← 床に当たって消えるか
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("kabe"))
        {
            // プレイヤーに当たったら弾を削除
            Destroy(gameObject);
        }
        if (isFloor && collision.gameObject.CompareTag("Wall"))
        {
            // プレイヤーに当たったら弾を削除
            Destroy(gameObject);
        }
    }
    
}