using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  // カメラが追従する対象
    public float smoothSpeed = 0.125f;  // カメラの追従のスムーズさ
    public Vector3 offset;  // カメラと対象との距離

    void LateUpdate()
    {
        // 追従する目標位置を設定（offsetを加えてカメラの位置を調整）
        Vector3 desiredPosition = target.position + offset;

        // 目標位置にスムーズに移動
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // カメラを新しい位置に移動
        transform.position = smoothedPosition;
    }
}