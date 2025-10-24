// PlayerAttack.cs （修正版）
using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public Collider swordCollider;
    public float attackDuration = 0.2f;

    [Header("Attack Sound Settings")]
    public AudioClip attackSound;               // 攻撃時の音声
    public bool playSound = true;               // InspectorでON/OFF切り替え
    private AudioSource audioSource;

    private PlayerState playerState; // PlayerStateへの参照
    private Animator animator; 

    void Start()
    {
        swordCollider.enabled = false;
        // 自分自身（Player）が持っているPlayerStateを取得
        playerState = GetComponent<PlayerState>(); 
        animator = GetComponent<Animator>(); // ★ Animatorを取得
        audioSource = GetComponent<AudioSource>(); // AudioSourceを取得

        if (audioSource == null && playSound)
        {
            Debug.LogWarning("AudioSource が見つかりません。攻撃音が鳴りません。");
        }
   }

    void Update()
    {
        // 攻撃中でないときだけ次の攻撃ができるようにする
        if (Input.GetKeyDown(KeyCode.Space) && !playerState.isAttacking)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        playerState.isAttacking = true; 

        // 攻撃音を再生 
        if (playSound && audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
                
        // 攻撃アニメーションの開始 
        animator.SetTrigger("AttackTrigger"); 

        // 攻撃判定のタイミングをアニメーションに合わせるために、少し待つ
        yield return new WaitForSeconds(0.2f); 
        
        swordCollider.enabled = true;
        
        // 剣の判定時間 (ここではコルーチンの遅延で制御)
        yield return new WaitForSeconds(attackDuration);
        
        swordCollider.enabled = false;
        playerState.isAttacking = false;
    }
}


// using UnityEngine;
// using System.Collections;

// public class PlayerAttack : MonoBehaviour
// {
//     public Collider swordCollider;
//     public float attackDuration = 0.3f;

//     [Header("Attack Sound Settings")]
//     public AudioClip attackSound;               // 攻撃時の音声
//     public bool playSound = true;               // InspectorでON/OFF切り替え
//     private AudioSource audioSource;

//     private PlayerState playerState; // PlayerStateへの参照

//     void Start()
//     {
//         swordCollider.enabled = false;
//         playerState = GetComponent<PlayerState>();
//         audioSource = GetComponent<AudioSource>(); // AudioSourceを取得

//         if (audioSource == null && playSound)
//         {
//             Debug.LogWarning("AudioSource が見つかりません。攻撃音が鳴りません。");
//         }
//     }

//     void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Space) && !playerState.isAttacking)
//         {
//             StartCoroutine(Attack());
//         }
//     }

//     private IEnumerator Attack()
//     {
//         playerState.isAttacking = true;
//         swordCollider.enabled = true;

//         // ▼▼▼ 攻撃音を再生 ▼▼▼
//         if (playSound && audioSource != null && attackSound != null)
//         {
//             audioSource.PlayOneShot(attackSound);
//         }

//         yield return new WaitForSeconds(attackDuration);
//         swordCollider.enabled = false;
//         playerState.isAttacking = false;
//     }
// }