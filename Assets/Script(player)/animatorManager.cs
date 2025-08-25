using UnityEngine;
using System.Collections;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;      // Animator 컴포넌트 참조
    int horizontal;         // "Horizontal" 파라미터 해시
    int vertical;           // "Vertical" 파라미터 해시

    public bool IsAttacking = false;   // 공격 상태 플래그
    public bool IsDamaged = false;     // 피격 상태 플래그

    public InputManager inputManager;  // 입력 매니저 (반드시 연결 필요)

    int upperBodyLayerIndex = -1;      // 상체 애니메이션 레이어 인덱스 저장용

    private float attackCooldown = 0f;  // 공격 쿨타임
    private float cooldownTimer = 0f;   // 쿨타임 경과 시간
    private bool isInCooldown = false;  // 쿨타임 상태 플래그

    private PlayerStamina playerStamina;  // 플레이어 스테미나 상태 확인용
    private PlayerDamaged playerDamaged;  // 플레이어 피격 및 회복 상태 확인용
    private PlayerLocomotion playerLocomotion;
    private WeaponHitbox weaponHitbox;

    private bool canCombo = false;         // 콤보 입력 허용 여부
    private float comboWindow = 2.0f;      // 콤보 입력 가능 시간 (초)
    private float comboTimer = 0f;         // 콤보 타이머
    private bool comboQueued = false;      // 콤보 입력이 들어왔는지 여부
    public bool isComboed = false;        //이미 콤보 공격을 했는지
    public bool isComboing = false;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip chargeSound;
    [SerializeField] private AudioClip SmashSoundP;  // 콤보 공격 사운드

    private void Awake()
    {
        animator = GetComponent<Animator>();
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");

        upperBodyLayerIndex = animator.GetLayerIndex("UpperBodyLayer");

        playerStamina = GetComponent<PlayerStamina>();
        playerDamaged = GetComponent<PlayerDamaged>();
        playerLocomotion = GetComponent<PlayerLocomotion>();

        // WeaponHitbox 초기화 추가
        weaponHitbox = GetComponentInChildren<WeaponHitbox>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogWarning("AnimatorManager: AudioSource가 연결되지 않았습니다. Inspector에서 할당해주세요.");
            }
        }
    }


    private void Update()
    {
        // 공격 쿨타임 타이머 관리
        if (isInCooldown)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= attackCooldown)
            {
                isInCooldown = false;      // 쿨타임 종료
                cooldownTimer = 0f;
                animator.speed = 1f;       // 애니메이터 정상 속도 복구
            }
        }
        // 콤보 입력 타이머 처리
        if (canCombo)
        {
            comboTimer += Time.deltaTime;
            if (comboTimer >= comboWindow)
            {
                canCombo = false;       // 콤보 윈도우 종료
                comboQueued = false;    // 큐도 초기화
            }
        }
    }

    // 공격 애니메이션 재생 메서드
    public void PlayAttackAnimation()
    {
        if (IsDamaged)
            return;

        // 탈진 상태나 회복 중이면 공격 불가
        if ((playerStamina != null && playerStamina.isForcedWalk) ||
            (playerDamaged != null && playerDamaged.isHealing))
            return;

        // 구르기 중이거나 공격 중이거나 쿨타임이면 공격 금지
        if (IsAttacking || isInCooldown || (playerLocomotion != null && playerLocomotion.isRolling))
            return;

        IsAttacking = true;
        animator.SetBool("IsAttacking", true);

        animator.CrossFade("Attack", 0.5f, 0);
        animator.SetTrigger("AttackTrigger");

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    // 공격 애니메이션 시작 시 호출 (애니메이션 이벤트 등)
    public void OnAttackAnimationStart()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
            sword.StartAttack(); // 공격 시작 처리
    }

    // 공격 애니메이션 종료 시 호출 (애니메이션 이벤트 등)
    public void OnAttackAnimationEnd()
    {
        PlayerSwordAttack sword = GetComponentInChildren<PlayerSwordAttack>();
        if (sword != null)
            sword.EndAttack();

        EndAttack();

        // 콤보 입력 대기 시작
        if (!isComboed)
        {
            canCombo = true;
            comboTimer = 0f;

            isInCooldown = true;
            cooldownTimer = 0f;
            animator.speed = 0f; // 잠깐 멈춰있는 상태
        }
    }

    // 공격 상태 종료 처리
    public void EndAttack()
    {
        IsAttacking = false;
        animator.SetBool("IsAttacking", false);
        animator.ResetTrigger("AttackTrigger");
        animator.ResetTrigger("ComboTrigger");

        // 상체 레이어 가중치 복구
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);

        inputManager.comboAllowed = true;
        inputManager.attackAllowed = true;
    }

    // 이동 입력값을 받아 애니메이터 파라미터에 적용하는 메서드
    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        if (IsAttacking || isInCooldown)
            return; // 공격 중 또는 쿨타임 중일 때 이동 애니메이션 변경 불가

        float snappedHorizontal;
        float snappedVertical;
        inputManager.attackAllowed = true;
        // 입력값 스냅 처리 (0, ±0.5, ±1)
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

        // 스프린트 상태일 때 수직 값 강제 설정
        if (isSprinting)
        {
            snappedHorizontal = horizontalMovement;
            snappedVertical = 2;
        }

        // 탈진 상태일 때 수직 값 조정 (걷기 속도용)
        if (isForcedWalk)
        {
            if (Mathf.Approximately(verticalMovement, 0f) && Mathf.Approximately(horizontalMovement, 0f))
                snappedVertical = 0f;
            else
                snappedVertical = 0.5f;
        }

        // 애니메이터에 값 세팅, 부드러운 보간 포함 (0.1초 감쇠)
        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);
    }

    // 공격 중 Root Motion 이동 처리 (애니메이터가 이동량을 직접 제어)
    void OnAnimatorMove()
    {
        // 공격 중이거나 구르기 중일 때만 Root Motion 이동 적용
        if (!IsAttacking && (playerLocomotion == null || !playerLocomotion.isRolling))
            return;

        Vector3 deltaPosition = animator.deltaPosition;
        deltaPosition.y = 0;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.MovePosition(rb.position + deltaPosition);
        }
        else
        {
            transform.position += deltaPosition;
        }
    }


    public bool IsInCooldown()
    {
        return isInCooldown; // 쿨타임 상태 반환
    }

    // 피격 애니메이션 재생
    public void PlayDamageAnimation()
    {
        inputManager.attackAllowed = true;
        ResetAttackState(); // 공격 상태 초기화 후 피격 처리

        animator.SetTrigger("Hit");
    }
    public void ResetAttackState()
    {
        // 공격 관련 상태만 정리
        EndAttack();


        IsAttacking = false;
        isInCooldown = false;


        // 트리거 리셋
        animator.ResetTrigger("AttackTrigger");
        animator.ResetTrigger("ComboTrigger");
        animator.SetBool("IsAttacking", false);
        if (weaponHitbox != null)//이펙트
        {
            weaponHitbox.StopChargeEffect();
        }
        // 무기 콜라이더 및 차지 이펙트 비활성화
        if (weaponHitbox != null)
        {
            weaponHitbox.DisableHitbox();
        }

        // Base Layer는 건드리지 말고 UpperBody만 제어
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);

        animator.speed = 1f; // 애니메이터 정상 속도 복구
    }

    // 피격 시작 시 처리
    public void OnDamageStart()
    {
        IsDamaged = true;

        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f); // 상체 레이어 비활성화
    }

    // 피격 종료 시 처리
    public void OnDamageEnd()
    {
        IsDamaged = false;
        animator.ResetTrigger("Hit");
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f); // 상체 레이어 복구
        
    }

    // 구르기 시작 처리 (트리거 기반)
    public void StartRoll()
    {
        // 구르기 트리거 세팅
        animator.SetTrigger("RollTrigger");


        // 부드러운 전환을 위해 CrossFade도 동시에 호출 (롤 애니메이션 이름 "Roll3")
        animator.CrossFade("Roll3", 0.1f);

        // 구르기 중에는 상체 레이어 가중치 0으로 (상체 애니메이션 끄기)
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    // 구르기 종료 처리
    public void EndRoll()
    {
        animator.ResetTrigger("RollTrigger");
        // 구르기 끝나면 상체 레이어 가중치 복구
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 1f);
    }

    public void PlayComboAttack()
    {
        if (!canCombo || IsAttacking || IsDamaged || isInCooldown)
            return;

        // 공격 조건과 동일하게 막기
        if ((playerStamina != null && playerStamina.isForcedWalk) ||
            (playerDamaged != null && playerDamaged.isHealing) ||
            (playerLocomotion != null && playerLocomotion.isRolling))
            return;

        Debug.Log("콤보 실행");

        canCombo = false; // 콤보 타이머 종료
        comboQueued = false;
        isComboed = true;
        isComboing = true;
        IsAttacking = true;
        animator.SetBool("IsAttacking", true);
        animator.SetTrigger("ComboTrigger");
        
        if (upperBodyLayerIndex != -1)
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
    }

    public void PlayChargeEffect()
    {
        if (audioSource != null && chargeSound != null)
        {
            audioSource.PlayOneShot(chargeSound);
        }
        else
        {
            Debug.LogWarning("AnimatorManager: Charge 사운드 재생 실패 (AudioSource 또는 AudioClip 누락)");
        }
    }

    public void comboingEnd()
	{
        isComboing = false;
        animator.ResetTrigger("ComboTrigger");
        animator.SetBool("IsAttacking", false);

        
    }
    
    public void comboed()
	{
        isComboed = false;
	}
    public void ComboSound()
    {
        if (audioSource != null && SmashSoundP != null)
        {
            audioSource.PlayOneShot(SmashSoundP);
        }
        else
        {
            Debug.LogWarning("AnimatorManager: SmashSoundP 재생 실패 (AudioSource 또는 AudioClip 누락)");
        }
    }
}
