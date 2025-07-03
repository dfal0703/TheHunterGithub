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

	private void Awake()
	{
		inputManager = GetComponent<InputManager>();
		playerRigidbody = GetComponent<Rigidbody>();
		cameraObject = Camera.main.transform;
	}

	public void HandleAllMovement()
	{
		HandleMovement();
		HandleRotation();
	}

	private void HandleMovement()//움직임 조종
	{
		moveDirection = cameraObject.forward * inputManager.verticalInput;//Movement Input
		moveDirection += cameraObject.right * inputManager.horizontalInput;
		moveDirection.Normalize();
		moveDirection.y = 0;

		float speed = walkingspeed;
		if (isSprinting)
		{
			speed = sprintingSpeed; // 질주 속도
		}
		else if (inputManager.moveAmount >= 0.5f)
		{
			speed = runningSpeed; // 달리기 속도
		}

		Vector3 movementVelocity = moveDirection * speed;

		// y축 속도 유지 (중력, 점프 등 영향을 위해)
		movementVelocity.y = playerRigidbody.linearVelocity.y;

		// 직접 linearVelocity 대신 velocity로 변경하여 안정성 개선
		playerRigidbody.linearVelocity = movementVelocity;
	}

	private void HandleRotation()
	{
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