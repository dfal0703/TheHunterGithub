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

    private PlayerDamaged playerDamaged; // 포션 회복 중 상태 체크용
    private AnimatorManager animatorManager; // 공격 중 체크용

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

    private void HandleMovement() // 움직임 조종
    {
        if (animatorManager.IsAttacking)
        {
            isSprinting = false; // 공격 중이면 스프린트 무시
        }
        if (GetComponent<AnimatorManager>().IsAttacking)
        {
            // Root Motion으로 대체되므로 Rigidbody 이동 제거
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
        // 공격 중에는 회전 금지 (카메라 회전은 허용)
        if (GetComponent<AnimatorManager>().IsAttacking)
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