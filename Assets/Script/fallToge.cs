using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DistanceFallingSpike : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("この距離までプレイヤーが近づくと作動")]
    [SerializeField] private float triggerDistance = 5f;

    [Tooltip("プレイヤーを検知してからトゲが落ちるまでの時間（秒）")]
    [SerializeField] private float fallDelay = 0.5f;

    [Tooltip("トゲが落ちてから再出現するまでの時間（秒）")]
    [SerializeField] private float respawnTime = 3f;

    private Rigidbody rb;
    private Transform playerTransform;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool isReady = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // 最初は物理演算を無効化

        // 初期位置を保存
        startPosition = transform.position;
        startRotation = transform.rotation;

        // プレイヤーを探してTransformを保持
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        // プレイヤーが見つかっていて、かつトゲが待機状態なら距離を監視
        if (isReady && playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            // プレイヤーが設定した距離内に入ったら作動
            if (distanceToPlayer <= triggerDistance)
            {
                StartCoroutine(FallAndRespawn());
            }
        }
    }

    private IEnumerator FallAndRespawn()
    {
        isReady = false;

        yield return new WaitForSeconds(fallDelay);

        // 物理演算を有効にして落下させる
        rb.isKinematic = false;

        yield return new WaitForSeconds(respawnTime);

        // 物理演算を無効化
        rb.isKinematic = true;
        
        // 速度と角速度をリセット
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        // 位置と回転を初期状態に戻す
        transform.position = startPosition;
        transform.rotation = startRotation;

        isReady = true;
    }
}