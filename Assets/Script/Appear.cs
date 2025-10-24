using UnityEngine;

public class Appear : MonoBehaviour
{
    public GameObject player;           // プレイヤー
    public GameObject trapPrefab;       // 出現させる罠プレハブ
    public Vector3 spawnPosition;       // 出現位置
    public float triggerDistance = 1f;  // 発動距離(playerとの距離)
    public bool playSound = true;       // 効果音を鳴らすかどうか（Inspectorで切り替え）

    private bool hasSpawned = false;

    void Update()
    {
        if (hasSpawned) return;

        float distance = Vector3.Distance(player.transform.position, spawnPosition);
        if (distance <= triggerDistance)
        {
            GameObject enemyObj = Instantiate(trapPrefab, spawnPosition, Quaternion.identity);

            // 効果音を再生（trapPrefab 側の AudioSource）
            if (playSound)
            {
                AudioSource audio = enemyObj.GetComponent<AudioSource>();
                if (audio != null)
                {
                    audio.Play();
                }
            }

            // プレイヤーを渡す（ChasingEnemy コンポーネントを探す）
            ChasingEnemy ce = enemyObj.GetComponent<ChasingEnemy>();
            if (ce != null)
            {
                ce.SetPlayer(player.transform);
            }

            hasSpawned = true;
        }
    }
}


