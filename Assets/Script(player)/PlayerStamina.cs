using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
    public float maxStamina = 100f;             // 최대 스테미나
    public float currentStamina;                // 현재 스테미나

    public float staminaDrainRate = 10f;        // 초당 스테미나 감소량 (달릴 때)
    public float staminaRecoveryRate = 6f;     // 초당 스테미나 회복량 (회복 시)
    public float staminaRecoveryDelay = 1.5f;   // 회복 시작까지 대기 시간

    private float recoveryTimer = 0f;           // 회복 대기 타이머
    private float forcedWalkTimer = 0f;         // 강제 걷기 유지 타이머

    private PlayerLocomotion playerLocomotion;  // 플레이어 이동 제어 스크립트
    private InputManager inputManager;          // 입력 처리 스크립트
    private PlayerDamaged playerDamaged;        // 플레이어 체력 및 회복 상태 관리 스크립트

    public Slider staminaBar;                   // 스테미나 UI 슬라이더

    public bool isForcedWalk = false;           // 강제 걷기 상태 여부


    public AnimatorManager animatorManager;     // 애니메이터 매니저 참조

    void Start()
    {
        playerLocomotion = GetComponent<PlayerLocomotion>();
        inputManager = GetComponent<InputManager>();
        playerDamaged = GetComponent<PlayerDamaged>();

        currentStamina = maxStamina;

        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }
    }

    void Update()
    {
        bool isSprinting = playerLocomotion.isSprinting;
        bool isHealing = playerDamaged != null && playerDamaged.isHealing;
        bool isRolling = playerLocomotion != null && playerLocomotion.isRolling;

        // 공격 중이거나 포션 사용 중일 때 스프린트(스테미나 감소) 강제 중지
        if ((animatorManager != null && animatorManager.IsAttacking) || isHealing)
        {
            // 공격 또는 포션 사용 중이라면 스프린트 끄기
            if (playerLocomotion.isSprinting)
                playerLocomotion.isSprinting = false;

            // 스테미나 감소 및 회복 모두 일시 중지 (변동 없음)
        }
        else
        {
            // 스테미나가 0이 되었고 강제 걷기 상태가 아니라면
            if (currentStamina <= 0f && !isForcedWalk)
            {
                isForcedWalk = true;              // 강제 걷기 시작
                forcedWalkTimer = 4f;             // 4초간 유지
                Debug.Log("탈진 상태. 4초간 걷습니다.");
                playerLocomotion.isSprinting = false; // 스프린트 강제 종료
            }

            // 강제 걷기 상태 처리
            if (isForcedWalk)
            {
                forcedWalkTimer -= Time.deltaTime;   // 타이머 감소
                if (forcedWalkTimer <= 0f)
                    isForcedWalk = false;             // 강제 걷기 해제
            }

            // 스프린트 중 스테미나 감소
            if (isSprinting && currentStamina > 0f && !isForcedWalk)
            {
                currentStamina -= staminaDrainRate * 1.15f * Time.deltaTime;
                if (currentStamina < 0f)
                    currentStamina = 0f;

                recoveryTimer = 0f;                  // 회복 타이머 초기화
            }
            else
            {
                // 구르기 중에도 회복 타이머 초기화 (회복 지연)
                if (isRolling)
                {
                    recoveryTimer = 0f;
                }
                else
                {
                    // 회복 대기 시간 계산
                    recoveryTimer += Time.deltaTime;

                    if (recoveryTimer >= staminaRecoveryDelay && currentStamina < maxStamina)
                    {
                        currentStamina += staminaRecoveryRate * Time.deltaTime;
                        if (currentStamina > maxStamina)
                            currentStamina = maxStamina;
                    }
                }
            }
        }

        // UI 슬라이더 갱신
        if (staminaBar != null)
            staminaBar.value = currentStamina;

        // 애니메이션 값 업데이트 (입력값 가져오기 예시)
        if (animatorManager != null && inputManager != null)
        {
            float h = inputManager.GetHorizontalInput();
            float v = inputManager.GetVerticalInput();

            animatorManager.UpdateAnimatorValues(h, v, isSprinting, isForcedWalk);
        }
    }

}
