using UnityEngine;

public class OneWayTriggerPlatform : MonoBehaviour
{
void OnTriggerEnter(Collider other)
{
if (other.CompareTag("Player") || other.CompareTag("IgnoreEnemy"))
{
// プレイヤーのY座標が床より高い＝上から来た
if (other.transform.position.y > transform.position.y)
{
// 床の当たり判定を一時的に有効化
Collider platform = GetComponent<Collider>();
platform.isTrigger = false;
}
}
}

void OnCollisionExit(Collision collision)
{
if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("IgnoreEnemy"))
{
// プレイヤーが離れたらまたすり抜け状態に戻す
GetComponent<Collider>().isTrigger = true;
}
}
}