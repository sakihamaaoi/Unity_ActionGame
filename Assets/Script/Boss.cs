using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class BossEnemy : Enemy
{
    [SerializeField] private int bossHealth = 5;
    [SerializeField] private float moveStep = 1f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private GameObject knifePrefab;
    [SerializeField] private Transform knifeSpawnPoint;
    [SerializeField] private Transform player;

    private Rigidbody rb;
    private Vector3 startPosition;
    
    protected override void Start()
    {
        SetMaxHealth(bossHealth);
        base.Start();

        rb = GetComponent<Rigidbody>();

        // プレイヤー自動取得
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        startPosition = transform.position;

        // Rigidbody 設定
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false; 
        rb.isKinematic = true; // transform.positionで動かすので true

        // 開始時にZ座標を固定
        transform.position = new Vector3(transform.position.x, transform.position.y, 2f);

        startPosition = transform.position;
        StartCoroutine(BossPattern());
    }

    protected override void Move()
    {
        // Coroutineで制御するため未使用
    }

    IEnumerator BossPattern()
    {
        while (true)
        {
            for (int i = 0; i < 2; i++)
            {
                FacePlayerHorizontally();
                yield return StepAndThrow(-1); // 左へ
                FacePlayerHorizontally();
                yield return StepAndThrow(1);  // 右へ
            }

            FacePlayerHorizontally();
            yield return FloatAndFanThrow();

            yield return MoveTo(startPosition);
        }
    }

    IEnumerator StepAndThrow(int direction)
    {
        for (int i = 0; i < 2; i++)
        {
            Vector3 target = transform.position + Vector3.right * direction * moveStep;
            target.z = 2f;
            yield return MoveTo(target);
        }

        // プレイヤーの方向に向かってナイフを投げる（水平）
        Vector3 targetPosition = new Vector3(player.position.x, knifeSpawnPoint.position.y, player.position.z);
        Vector3 directionToPlayer = (targetPosition - knifeSpawnPoint.position).normalized;

        ThrowKnife(directionToPlayer);
        yield return new WaitForSeconds(2f);
    }

    void ThrowKnife(Vector3 direction)
{
    // Z座標を2fに固定した位置で生成
    Vector3 spawnPos = knifeSpawnPoint.position;
    spawnPos.z = 2f;

    GameObject knife = Instantiate(knifePrefab, spawnPos, Quaternion.identity);
    Rigidbody knifeRb = knife.GetComponent<Rigidbody>();

    if (knifeRb != null)
    {
        // XY平面上に限定（z=0にする）
        Vector3 adjustedDirection = direction;
        adjustedDirection.z = 0f;

        knifeRb.linearVelocity = adjustedDirection.normalized * 4f;
    }
    else
    {
        Debug.LogError("Knife prefab に Rigidbody が付いていません！");
    }
}

    IEnumerator FloatAndFanThrow()
{
    Vector3 floatPos = startPosition + Vector3.up * 2f;
    floatPos.z = 2f;
    yield return MoveTo(floatPos);

    // プレイヤー方向のXY平面上の方向ベクトルを取得（Zは固定）
    Vector3 toPlayer = player.position - transform.position;
    toPlayer.z = 0;
    Vector3 centerDir = toPlayer.normalized;

    int count = 5;
    float angleStep = 90f / (count - 1);

    for (int i = 0; i < count; i++)
    {
        float angle = -45f + i * angleStep;

        // Z軸回転で扇状に角度をずらす
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Vector3 throwDir = rotation * centerDir;

        ThrowKnife(throwDir);
    }

    yield return new WaitForSeconds(2f);
}


    IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            transform.position = new Vector3(transform.position.x, transform.position.y, 2f); // z固定
            yield return null;
        }
    }

    private void FacePlayerHorizontally()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        if (Mathf.Abs(toPlayer.x) > 0.01f)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = -Mathf.Sign(toPlayer.x) * Mathf.Abs(localScale.x);
            transform.localScale = localScale;
        }
    }

    protected override void Die()
    {
        Debug.Log("ボスを倒した！");
        base.Die();
    }
}
