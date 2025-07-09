using UnityEngine;
using System.Collections;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;      // Animator 컴포넌트 참조
    int horizontal;         // "Horizontal" 해시
    int vertical;           // "Vertical" 해시

    public bool IsAttacking = false;
    public InputManager inputManager; // 반드시 연결 필요

    private void Awake()
    {
        animator = GetComponent<Animator>();            // Animator 할당
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");
    }

    public void PlayAttackAnimation()
    {
        if (IsAttacking) return; // 중복 방지

        IsAttacking = true;
        animator.SetBool("IsAttacking", true); // 애니메이터에 알림
        animator.SetTrigger("AttackTrigger");



        // 이동 및 회전 제한을 위해 이벤트로 해제
        StartCoroutine(ResetAttackFlag());
    }

    IEnumerator ResetAttackFlag()
    {
        yield return new WaitForSeconds(1.2f); // 애니메이션 길이에 맞춰 조정
        IsAttacking = false;
        animator.SetBool("IsAttacking", false); // 종료 알림
        
        
    }


    // 애니메이터 파라미터 업데이트 함수
    // isForcedWalk = true 이면 입력 없어도 걷기 또는 멈추면 Idle 처리
    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        float snappedHorizontal;
        float snappedVertical;

        #region Snapped Horizontal
        if (horizontalMovement > 0 && horizontalMovement < 0.55f)
            snappedHorizontal = 0.5f;
        else if (horizontalMovement > 0.55f)
            snappedHorizontal = 1;
        else if (horizontalMovement < 0 && horizontalMovement > -0.55f)
            snappedHorizontal = -0.5f;
        else if (horizontalMovement < -0.55f)
            snappedHorizontal = -1;
        else
            snappedHorizontal = 0;
        #endregion

        #region Snapped Vertical
        if (verticalMovement > 0 && verticalMovement < 0.55f)
            snappedVertical = 0.5f;
        else if (verticalMovement > 0.55f)
            snappedVertical = 1;
        else if (verticalMovement < 0 && verticalMovement > -0.55f)
            snappedVertical = -0.5f;
        else if (verticalMovement < -0.55f)
            snappedVertical = -1;
        else
            snappedVertical = 0;
        #endregion

        if (isSprinting)
        {
            snappedHorizontal = horizontalMovement;
            snappedVertical = 2;
        }

        if (isForcedWalk)
        {
            if (Mathf.Approximately(verticalMovement, 0f) && Mathf.Approximately(horizontalMovement, 0f))
            {
                snappedVertical = 0f; // 입력 없으면 Idle
            }
            else
            {
                snappedVertical = 0.5f; // 입력 있으면 Walk
            }
        }

        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);
    }
}