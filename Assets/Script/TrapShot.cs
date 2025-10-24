using UnityEngine;

public class TrapShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;   // 投げる球のプレハブ
    [SerializeField] private Transform firePoint;   // 投げる方向のGameObject
    [SerializeField] private float shootInterval = 2f;  // 投げる間隔
    [SerializeField] private float projectileSpeed = 10f;   // 投げるスピード
    [SerializeField] private float initialDelay = 3f; // 最初の発射までの待機時間

    private float timer;

    void Start()
    {
        timer = -initialDelay; // マイナスにすることで初回だけ遅らせる
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= shootInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.forward * projectileSpeed; // firePointの青矢印方向
        }
    }
}
