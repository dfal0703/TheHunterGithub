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
		moveDirection = moveDirection + cameraObject.right * inputManager.horizontalInput;
		moveDirection.Normalize();
		moveDirection.y = 0;

		if (isSprinting)
		{
			moveDirection = moveDirection * sprintingSpeed;//질주
		}
		else

		if (inputManager.moveAmount>=0.5f)
		{
			moveDirection = moveDirection * runningSpeed;//뛰기
		}
		else
		{
			moveDirection = moveDirection * walkingspeed;//걷기
		}
		

		Vector3 movementVelocity = moveDirection;
		playerRigidbody.linearVelocity = movementVelocity;//playerRigidbody.Velocity 미사용으로
														  //>>playerRigidbody.linearVelocity 로 변경
	}

	private void HandleRotation()
	{
		Vector3 targetDirection = Vector3.zero;

		targetDirection = cameraObject.forward * inputManager.verticalInput;
		targetDirection = targetDirection + cameraObject.right * inputManager.horizontalInput;
		targetDirection.Normalize();
		targetDirection.y = 0;

		if (targetDirection == Vector3.zero)
			targetDirection = transform.forward;

		Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
		Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

		transform.rotation = playerRotation;
	}
}
