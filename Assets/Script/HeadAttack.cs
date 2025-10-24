using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadAttack : MonoBehaviour
{
    public AudioClip sound;
    public GameObject effectPrefab;
    private Rigidbody rb;
    public Transform headPoint;

    // Rayの長さ
    public float rayLength = 0.3f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // プレイヤーの頭の位置からRayを出す
        Vector3 rayStart = headPoint.position; 

        Ray ray = new Ray(rayStart, Vector3.up);
        RaycastHit hit;

        // デバッグ用Rayを表示（Sceneビュー）
        Debug.DrawRay(rayStart, Vector3.up * rayLength, Color.red);

        if (Physics.Raycast(ray, out hit, rayLength))
        {
            if (hit.collider.CompareTag("SoftBlock"))
            {
                Destroy(hit.collider.gameObject);

                AudioSource.PlayClipAtPoint(sound, transform.position); // ← 効果音の再生をコメントアウト

                
                if (rb.linearVelocity.y > 0)
                {
                    rb.AddForce(Vector3.down * rb.linearVelocity.y, ForceMode.Impulse);
                }
            }
            
        }
    }
}

