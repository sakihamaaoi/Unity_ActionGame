using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FallBlock : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField]
    private float fallDelay = 2f; // インスペクターから調整できる

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // （ポイント）Invoke("呼び出すメソッド名", 呼び出すまでの時間)
            // Fallという名前のメソッドを２秒後に呼び出す。
            Invoke("Fall", fallDelay);
        }
    }

    void Fall()
    {
        // （ポイント）isKinematicを無効化する。
        rb.isKinematic = false;
    }
}
