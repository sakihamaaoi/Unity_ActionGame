using UnityEngine;
using System.Collections;

public class RightMove : MonoBehaviour
{
    public enum MoveDirection { Right, Left, Up, Down }

    [Header("Movement Settings")]
    [SerializeField] private MoveDirection moveDirection = MoveDirection.Right;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float moveDelay = 1f;
    [SerializeField] private float moveDuration = 2f;

    [Header("Trigger Settings")]
    [SerializeField] private bool isPlayerTriggered = true;  // ★ プレイヤーで動作開始するか

    private Vector3 startPos;
    private Vector3 endPos;
    private bool isMoving = false;
    private float moveTimer = 0f;

    private Transform player;
    private bool isPlayerOnPlatform = false;
    private bool hasMoved = false;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + GetOffsetByDirection();

        if (!isPlayerTriggered)
        {
            // プレイヤー不要 → 自動開始
            StartCoroutine(MovePlatformAfterDelay());
        }
    }

    private Vector3 GetOffsetByDirection()
    {
        switch (moveDirection)
        {
            case MoveDirection.Right: return new Vector3(moveDistance, 0f, 0f);
            case MoveDirection.Left:  return new Vector3(-moveDistance, 0f, 0f);
            case MoveDirection.Up:    return new Vector3(0f, moveDistance, 0f);
            case MoveDirection.Down:  return new Vector3(0f, -moveDistance, 0f);
            default: return Vector3.zero;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isPlayerTriggered && !isMoving && !hasMoved)
            {
                StartCoroutine(MovePlatformAfterDelay());
            }

            isPlayerOnPlatform = true;
            player = collision.transform;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlatform = false;
            player = null;
        }
    }

    IEnumerator MovePlatformAfterDelay()
    {
        yield return new WaitForSeconds(moveDelay);
        isMoving = true;
        moveTimer = 0f;
    }

    void Update()
    {
        if (isMoving)
        {
            moveTimer += Time.deltaTime;
            float t = Mathf.Clamp01(moveTimer / moveDuration);
            Vector3 newPos = Vector3.Lerp(startPos, endPos, t);
            Vector3 deltaMove = newPos - transform.position;

            if (isPlayerOnPlatform && player != null)
            {
                player.position += deltaMove;
            }

            transform.position = newPos;

            if (t >= 1f)
            {
                isMoving = false;
                hasMoved = true;
            }
        }
    }
}
