using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
    public float sprintingSpeed = 7;
    public float rotationSpeed = 15;

    public PlayerDamaged playerDamaged; // 포션 회복 중 상태 체크용
    private AnimatorManager animatorManager; // 공격 중 체크용
    Animator animator;  // 추가

    void Start()
    {
        animator = GetComponent<Animator>(); // Animator 컴포넌트 할당
        // 기존 Start 내용...
    }
    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        cameraObject = Camera.main.transform;

        playerDamaged = GetComponent<PlayerDamaged>(); // 할당
        animatorManager = GetComponent<AnimatorManager>();
    }

    public void HandleAllMovement()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        if (playerDamaged == null)
            Debug.LogWarning("playerDamaged is null in PlayerLocomotion!");

        if (playerDamaged != null && playerDamaged.isDamaged)
        {
            Debug.Log("피격 중: 이동 제한 중"); // 이게 안 뜨면 위에서 걸림
            return;
        }

        // 공격 중이거나 딜레이 중이면 Root Motion 상태이므로 이동 막기
        if (animatorManager.IsAttacking || animatorManager.IsInCooldown())
        {
            isSprinting = false;

            // Rigidbody 강제 정지 (미끄러짐 방지)
            playerRigidbody.linearVelocity = Vector3.zero;
            return;
        }

        moveDirection = cameraObject.forward * inputManager.verticalInput;
        moveDirection += cameraObject.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        moveDirection.y = 0;

        float speed = walkingspeed; // 기본 속도는 걷기

        // 강제 걷기 상태 확인
        PlayerStamina stamina = GetComponent<PlayerStamina>();
        bool isForcedWalk = stamina != null && stamina.isForcedWalk;

        // 포션 회복 중인지 확인
        bool isHealing = playerDamaged != null && playerDamaged.isHealing;

        if (isForcedWalk || isHealing)
        {
            speed = walkingspeed; // 무조건 걷기 속도로 고정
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

        // y축 속도 유지 (중력 등)
        movementVelocity.y = playerRigidbody.linearVelocity.y;

        playerRigidbody.linearVelocity = movementVelocity;
    }

    private void HandleRotation()
    {
        if (playerDamaged != null && playerDamaged.isDamaged)
        {
            Debug.Log("피격 중: 회전 제한 중"); // 로그 추가
                                        // 피격 중 회전 제한 (playerlocomotion에서만 제한)
            return;
            var animatorManager = GetComponent<AnimatorManager>();
        }

        // 공격 중 또는 딜레이 중에는 회전 금지
        if (animatorManager.IsAttacking || animatorManager.IsInCooldown())
            return;

        Vector3 targetDirection = Vector3.zero;

        targetDirection = cameraObject.forward * inputManager.verticalInput;
        targetDirection += cameraObject.right * inputManager.horizontalInput;
        targetDirection.Normalize();
        targetDirection.y = 0;

        if (targetDirection == Vector3.zero)
            targetDirection = transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        transform.rotation = playerRotation;
    }
}