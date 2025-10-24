using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PassThroughPlatform : MonoBehaviour
{
    // この床自身のコライダー
    private Collider platformCollider;
    
    // 無視したいレイヤーをまとめて管理するLayerMask
    private LayerMask layersToIgnore;

    void Awake()
    {
        // 自身のコライダーを取得
        platformCollider = GetComponent<Collider>();
        
        // "player" と "IgnoreEnemy" の両方のレイヤーを指定してLayerMaskを作成
        layersToIgnore = LayerMask.GetMask("player", "IgnoreEnemy");
    }

    void OnCollisionEnter(Collision collision)
    {
        // 衝突してきた相手のレイヤーが、指定したLayerMaskに含まれているかチェック
        if ((layersToIgnore.value & (1 << collision.gameObject.layer)) != 0)
        {
            // 対象レイヤーなら、そのオブジェクトとの衝突判定を「無効」にします
            Physics.IgnoreCollision(platformCollider, collision.collider, true);
        }
    }
}