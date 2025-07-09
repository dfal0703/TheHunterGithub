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

        animator.speed = 0.65f; // 공격 속도 0.65배 느리게 재생

        animator.CrossFade("Attack", 0.1f, 0); // 베이스 레이어에서 공격 애니메이션 강제 실행
        animator.SetTrigger("AttackTrigger");

        // UpperBodyLayer 비활성화 (공격 중 충돌 방지)
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    public void OnAttackAnimationStart()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
        {
            sword.StartAttack(); // 실제 충돌 활성화
        }
    }

    // 애니메이션 이벤트용 종료 함수
    public void OnAttackAnimationEnd()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
        {
            sword.EndAttack(); // 충돌 종료
        }
    }

    // 공격 애니메이션 종료 처리 (StateMachineBehaviour에서 호출됨)
    public void EndAttack()
    {
        IsAttacking = false;
        animator.SetBool("IsAttacking", false);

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