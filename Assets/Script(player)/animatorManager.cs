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

    private float attackCooldown = 0f;
    private float cooldownTimer = 0f;
    private bool isInCooldown = false;

    private PlayerStamina playerStamina;  // 탈진 상태 확인용
    private PlayerDamaged playerDamaged;  // 포션 사용 중 여부 확인용

    private void Awake()
    {
        animator = GetComponent<Animator>();
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");

        upperBodyLayerIndex = animator.GetLayerIndex("UpperBodyLayer");

        playerStamina = GetComponent<PlayerStamina>();
        playerDamaged = GetComponent<PlayerDamaged>();
    }

    private void Update()
    {
        if (isInCooldown)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= attackCooldown)
            {
                isInCooldown = false;
                cooldownTimer = 0f;
                animator.speed = 1f;
            }
        }
    }

    public void PlayAttackAnimation()
    {
        if (IsDamaged)
            return;

        if ((playerStamina != null && playerStamina.isForcedWalk) ||
            (playerDamaged != null && playerDamaged.isHealing))
            return;

        if (IsAttacking || isInCooldown)
            return;

        IsAttacking = true;
        animator.SetBool("IsAttacking", true);

        animator.CrossFade("Attack", 0.5f, 0);
        animator.SetTrigger("AttackTrigger");

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    public void OnAttackAnimationStart()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
            sword.StartAttack();
    }

    public void OnAttackAnimationEnd()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
            sword.EndAttack();

        EndAttack();

        isInCooldown = true;
        cooldownTimer = 0f;

        animator.speed = 0f;
    }

    public void EndAttack()
    {
        IsAttacking = false;
        animator.SetBool("IsAttacking", false);

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);
    }

    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        if (IsAttacking || isInCooldown)
            return;

        float snappedHorizontal;
        float snappedVertical;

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
                snappedVertical = 0f;
            else
                snappedVertical = 0.5f;
        }

        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);
    }

    void OnAnimatorMove()
    {
        if (!IsAttacking)
            return;

        if (animator.IsInTransition(0))
            return;

        Vector3 deltaPosition = animator.deltaPosition;
        deltaPosition.y = 0;
        transform.position += deltaPosition;
    }

    public bool IsInCooldown()
    {
        return isInCooldown;
    }

    public void PlayDamageAnimation()
    {
        if (IsAttacking || IsInCooldown())
            ResetAttackState();

        animator.SetTrigger("Hit");
    }

    public void ResetAttackState()
    {
        IsAttacking = false;
        isInCooldown = false;
        animator.ResetTrigger("AttackTrigger");
        animator.SetBool("IsAttacking", false);
        animator.SetLayerWeight(0, 0f);
        animator.SetLayerWeight(1, 0f);
        animator.speed = 1f;
    }

    public void OnDamageStart()
    {
        IsDamaged = true;

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    public void OnDamageEnd()
    {
        IsDamaged = false;

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);
    }

    // 구르기 시작 처리 (Trigger 기반)
    public void StartRoll()
    {
        animator.SetTrigger("RollTrigger");

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    // 구르기 종료 처리
    public void EndRoll()
    {
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);
    }
}
