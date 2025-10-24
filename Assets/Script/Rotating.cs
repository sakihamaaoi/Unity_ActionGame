using UnityEngine;

public class OrbitingTrap : MonoBehaviour
{
    public enum OrbitPlane
    {
        XY,
        XZ,
        YZ
    }

    [SerializeField] private Transform centerPoint;    // 回転の中心
    [SerializeField] private float orbitSpeed = 90f;   // 回転速度 (度/秒)
    [SerializeField] private OrbitPlane orbitPlane = OrbitPlane.XZ;  // 回転面 (軸選択)

    private float currentAngle;
    private float orbitRadius;  // 半径（自動計算）

    private void Start()
    {
        if (centerPoint == null)
        {
            Debug.LogError("OrbitingTrap: centerPoint が設定されていません！");
            enabled = false;
            return;
        }

        // 初期半径を自動計算
        Vector3 offset = transform.position - centerPoint.position;

        switch (orbitPlane)
        {
            case OrbitPlane.XY:
                orbitRadius = new Vector2(offset.x, offset.y).magnitude;
                break;
            case OrbitPlane.XZ:
                orbitRadius = new Vector2(offset.x, offset.z).magnitude;
                break;
            case OrbitPlane.YZ:
                orbitRadius = new Vector2(offset.y, offset.z).magnitude;
                break;
        }

        // 初期角度も計算（現在位置から開始）
        currentAngle = GetInitialAngle(offset);
    }

    private void Update()
    {
        if (centerPoint == null) return;

        currentAngle += orbitSpeed * Time.deltaTime;
        float angleRad = currentAngle * Mathf.Deg2Rad;

        Vector3 newPosition = centerPoint.position;

        switch (orbitPlane)
        {
            case OrbitPlane.XY:
                newPosition.x += Mathf.Cos(angleRad) * orbitRadius;
                newPosition.y += Mathf.Sin(angleRad) * orbitRadius;
                newPosition.z = transform.position.z;  // Z固定
                break;

            case OrbitPlane.XZ:
                newPosition.x += Mathf.Cos(angleRad) * orbitRadius;
                newPosition.z += Mathf.Sin(angleRad) * orbitRadius;
                newPosition.y = transform.position.y;  // Y固定
                break;

            case OrbitPlane.YZ:
                newPosition.y += Mathf.Cos(angleRad) * orbitRadius;
                newPosition.z += Mathf.Sin(angleRad) * orbitRadius;
                newPosition.x = transform.position.x;  // X固定
                break;
        }

        transform.position = newPosition;
    }

    /// <summary>
    /// 初期角度（度）を offset から計算
    /// </summary>
    private float GetInitialAngle(Vector3 offset)
    {
        switch (orbitPlane)
        {
            case OrbitPlane.XY:
                return Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
            case OrbitPlane.XZ:
                return Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;
            case OrbitPlane.YZ:
                return Mathf.Atan2(offset.z, offset.y) * Mathf.Rad2Deg;
            default:
                return 0f;
        }
    }
}
