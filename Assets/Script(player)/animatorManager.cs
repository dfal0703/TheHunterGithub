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

    // 공격 관련 변수
    private float attackTimer = 0f;           // 공격 애니메이션 재생 시간 추적용 타이머
    private float attackDuration = 1.7f;      // 공격 애니메이션 전체 길이 (본인 애니메이션 길이에 맞게 조절)

    private float attackCooldown = 1.0f;      // 공격 후 딜레이 시간 (움직임 제한 유지)
    private float cooldownTimer = 0f;         // 딜레이 타이머

    private bool isInCooldown = false;        // 딜레이 상태 플래그

    private void Awake()
    {
        animator = GetComponent<Animator>();            // Animator 할당
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");

        // UpperBodyLayer 인덱스 찾기
        upperBodyLayerIndex = animator.GetLayerIndex("UpperBodyLayer");
    }

    private void Update()
    {
        if (IsAttacking)
        {
            attackTimer += Time.deltaTime;

            // 공격 애니메이션 재생 완료 시
            if (attackTimer >= attackDuration)
            {
                // 공격 상태 종료, 딜레이 상태 시작
                EndAttack();
                isInCooldown = true;
                cooldownTimer = 0f;
            }
        }
        else if (isInCooldown)
        {
            cooldownTimer += Time.deltaTime;

            // 딜레이 시간 경과 시 딜레이 상태 해제
            if (cooldownTimer >= attackCooldown)
            {
                isInCooldown = false;
                cooldownTimer = 0f;
            }
        }
    }

    public void PlayAttackAnimation()
    {
        if (IsAttacking || isInCooldown)
        {
            // 이미 공격 중이거나 딜레이 중이면 공격 입력 무시
            return;
        }

        IsAttacking = true;
        animator.SetBool("IsAttacking", true); // 애니메이터에 알림

        animator.CrossFade("Attack", 0.5f, 0); // 베이스 레이어에서 공격 애니메이션 강제 실행
        animator.SetTrigger("AttackTrigger");

        // UpperBodyLayer 비활성화 (공격 중 충돌 방지)
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);

        attackTimer = 0f;   // 공격 재생 시간 초기화
    }

    public void OnAttackAnimationStart()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
        {
            sword.StartAttack(); // 실제 충돌 활성화(공격)
        }
    }

    // 애니메이션 이벤트용 종료 함수
    public void OnAttackAnimationEnd()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
        {
            sword.EndAttack(); // 충돌 종료(공격)
        }
    }

    // 공격 애니메이션 종료 처리 (StateMachineBehaviour에서 호출됨)
    public void EndAttack()
    {
        IsAttacking = false;
        animator.SetBool("IsAttacking", false);

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);

        animator.speed = 1f; // 애니메이터 속도 원래대로 복원 (필요 없지만 안전하게 유지)

        attackTimer = 0f;      // 타이머 초기화
    }

    // 애니메이터 파라미터 업데이트 함수
    // isForcedWalk = true 이면 입력 없어도 걷기 또는 멈추면 Idle 처리
    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        // 공격 중이거나 딜레이 중이면 애니메이터 파라미터 갱신 금지 (움직임 애니메이션 강제 차단)
        if (IsAttacking || isInCooldown)
            return;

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

    void OnAnimatorMove()
    {
        // 공격 중에만 루트 모션으로 이동 처리
        if (!IsAttacking)
            return;

        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
        if (animator.IsInTransition(0))
            return; // 트랜지션 중이면 이동하지 않음

        Vector3 deltaPosition = animator.deltaPosition;
        deltaPosition.y = 0; // 수직 제거
        transform.position += deltaPosition;
    }

    public bool IsInCooldown()
    {
        return isInCooldown;
    }
}