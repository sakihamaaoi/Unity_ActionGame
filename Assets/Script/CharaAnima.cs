using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    private Animator animator;
    private QuadMover mover; // 移動スクリプトへの参照

    void Awake()
    {
        animator = GetComponent<Animator>();
        mover = GetComponent<QuadMover>();
    }

    void Update()
    {
        // QuadMoverのRigidbodyから現在の水平速度を取得
        float horizontalSpeed = mover.rb.linearVelocity.x; 
        
        // 0.1f以上の速度で移動しているかチェック
        bool isRunning = Mathf.Abs(horizontalSpeed) > 0.1f; 

        // Animatorのパラメーターを更新
        animator.SetBool("IsRunning", isRunning); 

        // 1. ジャンプ開始の検出（プレイヤーの入力と接地判定）
        if (Input.GetKeyDown(KeyCode.UpArrow) && mover.isGrounded)
        {
            animator.SetTrigger("JumpTrigger"); 
        }

        // 2. 接地状態のAnimatorへの伝達
        animator.SetBool("IsGrounded", mover.isGrounded);
    }
}