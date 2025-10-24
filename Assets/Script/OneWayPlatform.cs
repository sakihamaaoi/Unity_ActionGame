using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class OneWay : MonoBehaviour
{
    // この床自身のコライダー
    private Collider platformCollider;

    // 無視したいレイヤーをまとめて管理するLayerMask
    private LayerMask layersToIgnore;

    // 現在当たり判定を無視しているコライダーを保持するリスト
    private List<Collider> ignoredColliders = new List<Collider>();

    void Awake()
    {
        platformCollider = GetComponent<Collider>();
        // "player" と "IgnoreEnemy" の両方のレイヤーを指定してLayerMaskを作成
        layersToIgnore = LayerMask.GetMask("player", "IgnoreEnemy");
    }

    // "DetectionZone" のトリガーにオブジェクトが入った時に呼び出される
    private void OnTriggerEnter(Collider other)
    {
        // 相手のレイヤーが、無視したいレイヤーマスクに含まれているかチェック
        // これがLayerMaskを使った正しい判定方法です
        if ((layersToIgnore.value & (1 << other.gameObject.layer)) != 0)
        {
            // デバッグ用にログを表示
            Debug.Log(other.name + " との衝突を無視します。");

            // 衝突を無視する
            Physics.IgnoreCollision(platformCollider, other, true);

            // 後で元に戻すためにリストに追加
            if (!ignoredColliders.Contains(other))
            {
                ignoredColliders.Add(other);
            }
        }
    }

    // 毎フレーム呼び出される
    void Update()
    {
        for (int i = ignoredColliders.Count - 1; i >= 0; i--)
        {
            Collider ignoredCollider = ignoredColliders[i];

            // オブジェクトがnullまたは非アクティブになった場合の安全策
            if (ignoredCollider == null || !ignoredCollider.gameObject.activeInHierarchy)
            {
                ignoredColliders.RemoveAt(i);
                continue;
            }

            // 無視しているコライダーが床の上面より上に出たかチェック
            if (ignoredCollider.bounds.min.y > platformCollider.bounds.max.y)
            {
                // 当たり判定を元に戻す
                Physics.IgnoreCollision(platformCollider, ignoredCollider, false);
                ignoredColliders.RemoveAt(i); 
            }
        }
    }
}