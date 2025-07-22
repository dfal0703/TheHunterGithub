using UnityEngine;
using System.Collections;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;      // Animator 컴포넌트 참조
    int horizontal;         // "Horizontal" 해시
    int vertical;           // "Vertical" 해시

    public bool IsAttacking = false;
    public bool IsDamaged = false; // 피격 상태

    public InputManager inputManager; // 반드시 연결 필요

    int upperBodyLayerIndex = -1; // UpperBodyLayer 인덱스 저장용

    // 공격 관련 변수
    private float attackCooldown = 0f;      // 공격 후 딜레이 시간 (움직임 제한 유지)
    private float cooldownTimer = 0f;       // 딜레이 타이머
    private bool isInCooldown = false;      // 딜레이 상태 플래그

    //상태 참조용 외부 컴포넌트
    private PlayerStamina playerStamina;    // 탈진 상태 확인용
    private PlayerDamaged playerDamaged;    // 포션 사용 중 여부 확인용

    private void Awake()
    {
        animator = GetComponent<Animator>();            // Animator 할당
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");

        // UpperBodyLayer 인덱스 찾기
        upperBodyLayerIndex = animator.GetLayerIndex("UpperBodyLayer");

        // 상태 확인용 컴포넌트 할당
        playerStamina = GetComponent<PlayerStamina>();
        playerDamaged = GetComponent<PlayerDamaged>();

    }

    private void Update()
    {
        if (isInCooldown)
        {
            cooldownTimer += Time.deltaTime;

            // 딜레이 시간 경과 시 딜레이 상태 해제
            if (cooldownTimer >= attackCooldown)
            {
                isInCooldown = false;
                cooldownTimer = 0f;

                // 애니메이션 재생 재개
                animator.speed = 1f;
            }
        }
    }

    public void PlayAttackAnimation()
    {
        // 피격 상태에 따라 공격 및 이동 막기
        if (IsDamaged)
            return;

        //외부 상태 차단: 탈진 or 포션 사용 중일 경우 공격 금지
        if ((playerStamina != null && playerStamina.isForcedWalk) ||
            (playerDamaged != null && playerDamaged.isHealing))
        {
            //Debug.Log("공격 차단됨: 탈진 상태 또는 포션 사용 중");
            return;
        }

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

        // 공격 종료 및 딜레이 시작
        EndAttack();

        isInCooldown = true;
        cooldownTimer = 0f;

        // 현재 프레임에서 애니메이션 정지
        animator.speed = 0f;
    }

    // 공격 애니메이션 종료 처리 (StateMachineBehaviour 또는 이벤트에서 호출됨)
    public void EndAttack()
    {
        IsAttacking = false;
        animator.SetBool("IsAttacking", false);

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);

        // animator.speed = 0은 OnAttackAnimationEnd에서 처리함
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

        // Snapped Horizontal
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

        // Snapped Vertical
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
    public void PlayDamageAnimation()
    {
        if (IsAttacking || IsInCooldown())
        {
            Debug.Log("공격 중 피격 발생: 공격 상태 리셋");
            ResetAttackState(); // 아래처럼 정의
        }

        animator.SetTrigger("Hit"); // 애니메이터에서 피격 애니메이션 재생
        Debug.Log("피격 애니메이션 트리거 실행됨");
    }

    public void ResetAttackState()
    {
        IsAttacking = false;
        isInCooldown = false;
        animator.ResetTrigger("AttackTrigger");
        animator.SetBool("IsAttacking", false);
        animator.SetLayerWeight(0, 0f);
        animator.SetLayerWeight(1, 0f);

        animator.speed = 1f; // 혹시 멈춰있는 상태일 수도 있으므로 복구
    }
    public void OnDamageStart()
    {
        IsDamaged = true;

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f); // 상체 레이어 끄기
    }

    // 피격 애니메이션 종료 시 호출
    public void OnDamageEnd()
    {
        IsDamaged = false;

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f); // 상체 레이어 복구
    }

}