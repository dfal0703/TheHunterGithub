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

    public Slider staminaBar;                   // 스테미나 UI 슬라이더

    public bool isForcedWalk = false;           // 강제 걷기 상태 여부

    void Start()
    {
        playerLocomotion = GetComponent<PlayerLocomotion>();
        inputManager = GetComponent<InputManager>();

        currentStamina = maxStamina;

        // 슬라이더 설정
        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }
    }

    void Update()
    {
        bool isSprinting = playerLocomotion.isSprinting;

        // 스테미나가 0이 되었고 강제 걷기 상태가 아니라면
        if (currentStamina <= 0f && !isForcedWalk)
        {
            isForcedWalk = true;              // 강제 걷기 시작
            forcedWalkTimer = 3f;             // 3초간 유지
            Debug.Log("탈진 상태. 5초간 걷습니다.");
            playerLocomotion.isSprinting = false; // 스프린트 강제 종료
        }

        // 강제 걷기 상태 처리
        if (isForcedWalk)
        {
            forcedWalkTimer -= Time.deltaTime;   // 시간 감소
            if (forcedWalkTimer <= 0f)
            {
                isForcedWalk = false;            // 강제 걷기 해제
            }
        }

        // 스프린트 중일 때 스테미나 감소
        if (isSprinting && currentStamina > 0f && !isForcedWalk)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime; // 초당 감소
            if (currentStamina < 0f) currentStamina = 0f;

            recoveryTimer = 0f;                  // 회복 타이머 초기화
        }
        else
        {
            // 스프린트가 아닌 경우 회복 타이머 증가
            recoveryTimer += Time.deltaTime;

            // 일정 시간 이후 회복 시작
            if (recoveryTimer >= staminaRecoveryDelay && currentStamina < maxStamina)
            {
                currentStamina += staminaRecoveryRate * Time.deltaTime;
                if (currentStamina > maxStamina) currentStamina = maxStamina;
            }
        }

        // UI 슬라이더 갱신
        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
        }
    }
}