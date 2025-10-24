using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    public Transform target;
    public float speed = 10f;
    public float rotateSpeed = 3.5f;  // 追尾の遅れ具合（角度を変える速さ）

    
    private Vector3 currentDirection;

    void Start()
    {
        // 初期方向（前方）に向かって進み始める
        currentDirection = transform.forward;
    }

    void Update()
    {
        if (target == null) return;

        // 現在の位置からターゲットへの理想の方向
        Vector3 targetDir = (target.position - transform.position).normalized;

        // 今の方向からターゲット方向へ徐々に回転
        currentDirection = Vector3.RotateTowards(currentDirection, targetDir, rotateSpeed * Time.deltaTime, 0f);

        // 進行
        transform.position += currentDirection * speed * Time.deltaTime;

        transform.forward = currentDirection;
    }
}

