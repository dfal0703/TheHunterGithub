using UnityEngine;
using System.Collections;

public class PlayerLocomotion : MonoBehaviour
{
    InputManager inputManager;

    Vector3 moveDirection;
    Transform cameraObject;
    Rigidbody playerRigidbody;

    public bool isSprinting;

    [Header("Movement Speeds")]
    public float walkingspeed = 1.5f;
    public float runningSpeed = 5;
    public float sprintingSpeed = 7.5f;
    public float rotationSpeed = 15;

    public bool isRolling = false;            // 현재 구르기 중인지
    private float rollCooldown = 1f;          // 구르기 쿨타임 (1초)
    private float lastRollTime = -999f;       // 마지막 구르기 시간

    public float rollStaminaCost = 20f;       // 구르기 스태미나 소모량
    private bool isInvincible = false;         // 구르기 중 무적 상태

    public bool IsInvincible => isInvincible; // 외부 접근용 프로퍼티

    public PlayerDamaged playerDamaged;       // 피격 및 회복 상태 체크용
    private AnimatorManager animatorManager;  // 애니메이션 제어
    private PlayerStamina playerStamina;      // 스태미나 관련

    private Vector3 rollVelocity;              // 구르기 방향 속도 저장
    public float rollSpeed = 12f;              // 구르기 이동 속도
    public float rollDuration = 0.4f;          // 구르기 유지 시간

    float slopeLimit = 25f;
    public float slopeSlideSpeed = 5f;              // 경사면에서 미끄러짐 속도




    [Header("Ground Settings")]
    public float groundOffset = 0.05f; // 바닥과의 최소 거리
    public float groundRayLength = 1.2f; // 바닥 감지 거리
    public LayerMask groundLayer;

    bool IsOnSteepSlope(out Vector3 slideDirection)
    {
        slideDirection = Vector3.zero;

        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 1.5f, groundLayer))
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
            if (slopeAngle > slopeLimit)
            {
                slideDirection = Vector3.ProjectOnPlane(Vector3.down, hit.normal).normalized;
                return true;
            }
        }

        return false;
    }
    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        cameraObject = Camera.main.transform;

        playerDamaged = GetComponent<PlayerDamaged>();
        animatorManager = GetComponent<AnimatorManager>();
        playerStamina = GetComponent<PlayerStamina>();
    }

    private void Update()
    {
        // 피격 시작 시 구르기 중이라면 구르기 취소
        if (isRolling && playerDamaged != null && playerDamaged.isDamaged)
        {
            CancelRollDueToDamage();
        }
    }

    public void HandleAllMovement()
    {
        HandleMovement();
        HandleRotation();
        MaintainGroundOffset(); // 바닥과의 간격 유지
    }



    private void HandleMovement()
    {
        if (animatorManager != null && animatorManager.IsDamaged)
        {
            // 피격 중: 이동 제한
            return;
        }

        // 공격 중 또는 딜레이 중 Root Motion 상태라 이동 불가
        if (animatorManager.IsAttacking || animatorManager.IsInCooldown()||animatorManager.isComboing)
        {
            isSprinting = false;

            // Rigidbody 강제 정지(미끄러짐 방지)
            playerRigidbody.linearVelocity = Vector3.zero;
            return;
        }

        // 구르기 중에는 이동 막기
        if (isRolling)
        {
            // 이동 제어는 애니메이터 Root Motion에 맡기므로 직접 속도 변경 금지
            return;
        }
        Vector3 slideDirection;
        // 경사면 체크
        if (IsOnSteepSlope(out slideDirection))
        {
            Vector3 slideDir = Vector3.ProjectOnPlane(Vector3.down, transform.up).normalized;
            playerRigidbody.AddForce(slideDir * 5f, ForceMode.Acceleration);
            return;
        }

        moveDirection = cameraObject.forward * inputManager.verticalInput;
        moveDirection += cameraObject.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        moveDirection.y = 0;

        float speed = walkingspeed; // 기본 걷기 속도

        // 강제 걷기 상태(탈진, 회복 중)
        bool isForcedWalk = (playerStamina != null && playerStamina.isForcedWalk) ||
                            (playerDamaged != null && playerDamaged.isHealing);

        if (isForcedWalk)
        {
            speed = walkingspeed; // 걷기 고정
        }
        else if (isSprinting)
        {
            speed = sprintingSpeed; // 질주
        }
        else if (inputManager.moveAmount >= 0.5f)
        {
            speed = runningSpeed; // 달리기
        }

        Vector3 movementVelocity = moveDirection * speed;
        movementVelocity.y = playerRigidbody.linearVelocity.y; // y축 속도 유지

        playerRigidbody.linearVelocity = movementVelocity;
    }

    private void HandleRotation()
    {
        if (animatorManager != null && animatorManager.IsDamaged)
        {
            // 피격 중 회전 제한
            return;
        }

        if (animatorManager.IsAttacking || animatorManager.IsInCooldown()||animatorManager.isComboing)
            return;

        Vector3 targetDirection = cameraObject.forward * inputManager.verticalInput;
        targetDirection += cameraObject.right * inputManager.horizontalInput;
        targetDirection.Normalize();
        targetDirection.y = 0;

        if (targetDirection == Vector3.zero)
            targetDirection = transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        transform.rotation = playerRotation;
    }

    public void HandleRollInput()
    {
        //Debug.Log($"[HandleRollInput] isRolling: {isRolling}, lastRollTime: {lastRollTime}, Time.time: {Time.time}, rollCooldown: {rollCooldown}");
        if (isRolling)
        {
            //Debug.Log("[HandleRollInput] 이미 구르는 중입니다. 처리 중단.");
            return;
        }
        if (Time.time - lastRollTime < rollCooldown)
        {
            //Debug.Log("[HandleRollInput] 쿨타임 중입니다. 처리 중단.");
            return;
        }
        if (playerStamina == null || playerStamina.currentStamina < rollStaminaCost)
        {
            //Debug.Log("[HandleRollInput] 스태미나 부족으로 구르기 불가.");
            return;
        }
        if (animatorManager.IsAttacking || playerDamaged.isHealing || animatorManager.IsInCooldown())
        {
            //Debug.Log("[HandleRollInput] 공격 중 또는 회복 중, 또는 쿨타임 중 이어서 구르기 불가.");
            return;
        }
        if (animatorManager != null && animatorManager.IsDamaged)
        {
            //Debug.Log("[HandleRollInput] 피격 중이므로 구르기 불가.");
            return;
        }
        //Debug.Log("[HandleRollInput] 구르기 시작!");
        animatorManager.StartRoll();
        

        playerStamina.currentStamina -= rollStaminaCost;

        rollVelocity = transform.forward.normalized * rollSpeed;
        isRolling = true;
        lastRollTime = Time.time;
    }

    public void StartRollMovement()
    {
       // Debug.Log("[PlayerLocomotion] StartRollMovement 애니메이션 이벤트 호출됨");
        StartCoroutine(RollMovement());
    }

    private IEnumerator RollMovement()
    {
        float timer = 0f;

        while (timer < rollDuration)
        {
            playerRigidbody.linearVelocity = rollVelocity;
            timer += Time.deltaTime;
            yield return null;
        }

        playerRigidbody.linearVelocity = Vector3.zero; // 구르기 후 정지
    }

    /*private void HandleRolling()
    {
        if (inputManager.rollInput)
        {
            inputManager.rollInput = false;  // 입력 초기화
            HandleRollInput();
        }
    }*/

    public void StartInvincibility()
    {
        //Debug.Log("[PlayerLocomotion] 구르기 무적 시작 이벤트 호출됨");
        isInvincible = true;
        //if (playerDamaged != null)
            //playerDamaged.EnableInvincibility();
    }

    /*public void EndInvincibility()
    {
        Debug.Log("[PlayerLocomotion] 구르기 무적 종료 이벤트 호출됨");
        //if (playerDamaged != null)
            //playerDamaged.DisableInvincibility();
    }
    */
    public void EndRolling()
    {

        //Debug.Log("[PlayerLocomotion] 구르기 애니메이션 종료 이벤트 호출됨");
        isInvincible = false;//EndInvincibility()
        isRolling = false;

        animatorManager.EndRoll();
    }

    public void CancelRollDueToDamage()
    {
        //Debug.Log("[PlayerLocomotion] 피격으로 인해 구르기 취소!");

        isRolling = false;
        isInvincible = false;
        playerRigidbody.linearVelocity = Vector3.zero;

        animatorManager.EndRoll();
        EndRolling();

        if (inputManager != null)
        {
            inputManager.BlockRollInput();  // **입력 차단 호출**
        }
    }
    private void MaintainGroundOffset()
    {
        Vector3 origin = transform.position + Vector3.up * 0.3f;

        Vector3[] rayOrigins =
        {
        origin,
        origin + transform.right * 0.25f,   // 오른쪽 살짝
        origin - transform.right * 0.25f,   // 왼쪽 살짝
        origin + transform.forward * 0.25f, // 앞쪽 살짝
        origin - transform.forward * 0.25f  // 뒤쪽 살짝
    };

        foreach (var rayOrigin in rayOrigins)
        {
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, groundRayLength, groundLayer))
            {
                float targetY = hit.point.y + groundOffset;
                Vector3 pos = transform.position;
                if (pos.y < targetY)
                {
                    pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * 10f);
                    transform.position = pos;
                    return; // 하나라도 성공했으면 나감
                }
            }
        }
    }

}
