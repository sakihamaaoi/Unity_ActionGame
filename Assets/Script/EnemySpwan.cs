using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("敵の設定")]
    public GameObject enemyPrefab;      // 出現させる敵（Quad型Prefab）
    public float spawnInterval = 3f;    // 出現間隔（秒）
    public Vector3 spawnOffset = new Vector3(0, 0.5f, 0);  // 出現位置のオフセット

    [Header("出現数制限（オプション）")]
    public int maxEnemies = 10;         // 同時に存在できる敵の最大数（0以下で制限なし）

    private int currentEnemyCount = 0;

    void Start()
    {
        StartCoroutine(SpawnEnemyLoop());
    }

    IEnumerator SpawnEnemyLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (maxEnemies <= 0 || currentEnemyCount < maxEnemies)
            {
                SpawnEnemy();
            }
        }
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = transform.position + spawnOffset;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        currentEnemyCount++;
    }
}
