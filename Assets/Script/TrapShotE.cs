using UnityEngine;

public class TrapShooterE : MonoBehaviour
{
    [Header("Enemy Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float initialDelay = 3f;
    [SerializeField] private float launchForce = 5f;
    [SerializeField] private bool applyForce = true;

    [Header("Sound Settings")]
    [SerializeField] private bool playSound = true;              // ← InspectorでON/OFF
    [SerializeField] private AudioClip shootSound;               // 発射音
    [SerializeField] private float soundTriggerDistance = 5f;    // 音を鳴らす距離
    private AudioSource audioSource;

    private Transform player;
    private float timer;

    void Start()
    {
        timer = -initialDelay;

        if (firePoint == null)
        {
            firePoint = this.transform;
        }

        GameObject foundPlayer = GameObject.FindWithTag("Player");
        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
        else
        {
            Debug.LogWarning("Player が見つかりません。Tag 'Player' を確認してください。");
        }

        // AudioSourceの取得または追加
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= shootInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemyObj = Instantiate(enemyPrefab, firePoint.position, Quaternion.identity);

        if (applyForce)
        {
            Rigidbody rb = enemyObj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(firePoint.forward * launchForce, ForceMode.VelocityChange);
            }
        }

        // プレイヤーが近く、かつ playSound が ON の場合のみ音を鳴らす
        if (playSound && player != null && Vector3.Distance(transform.position, player.position) <= soundTriggerDistance)
        {
            if (shootSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(shootSound);
            }
        }
    }
}
