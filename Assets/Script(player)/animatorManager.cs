using UnityEngine;
using System.Collections;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;      // Animator 컴포넌트 참조
    int horizontal;         // "Horizontal" 해시
    int vertical;           // "Vertical" 해시

    public bool IsAttacking = false;
    public InputManager inputManager; // 반드시 연결 필요

    int upperBodyLayerIndex = -1; // UpperBodyLayer 인덱스 저장용

    private void Awake()
    {
        animator = GetComponent<Animator>();            // Animator 할당
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");

        // UpperBodyLayer 인덱스 찾기
        upperBodyLayerIndex = animator.GetLayerIndex("UpperBodyLayer");
    }

    public void PlayAttackAnimation()
    {
        if (IsAttacking) return; // 중복 방지

        IsAttacking = true;
        animator.SetBool("IsAttacking", true); // 애니메이터에 알림

        animator.speed = 0.5f; // 공격 속도 0.5배 느리게 재생

        animator.CrossFade("Attack", 0.1f, 0); // 베이스 레이어에서 공격 애니메이션 강제 실행
        animator.SetTrigger("AttackTrigger");

        // UpperBodyLayer 비활성화 (공격 중 충돌 방지)
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);

        // 이동 및 회전 제한을 위해 이벤트로 해제
        StartCoroutine(ResetAttackFlag());
    }

    IEnumerator ResetAttackFlag()
    {
        // 애니메이션 길이에 맞게 속도 반영 (원래 1.2초 * 2배)
        yield return new WaitForSeconds(1.2f * 2f);

        // 딜레이 추가 (원하는 만큼 조절 가능)
        yield return new WaitForSeconds(0.6f);

        IsAttacking = false;
        animator.SetBool("IsAttacking", false); // 종료 알림

        // UpperBodyLayer 다시 활성화 (공격 끝나면 복원)
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);

        animator.speed = 1f; // 애니메이터 속도 원래대로 복원
    }

    // 애니메이터 파라미터 업데이트 함수
    // isForcedWalk = true 이면 입력 없어도 걷기 또는 멈추면 Idle 처리
    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        if (IsAttacking)
            return; // 공격 중에는 움직임 파라미터 업데이트하지 않음 (애니 꿀렁임 방지)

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