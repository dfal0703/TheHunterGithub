using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InputManager : MonoBehaviour// input 시스템 관련 관리.
{
	public PlayerControls playerControls;
	AnimatorManager animatorManager;

	public Vector2 movementInput;
	public Vector2 cameraInput;

	private float moveAmount;

	public float cameraInputX;//카메라 x축 입력
	public float cameraInputY;//카메라 y축 입력

	public float verticalInput;//카메라 수직회전
	public float horizontalInput;//카메라 수평회전


	private void Awake()
	{
		animatorManager = GetComponent<AnimatorManager>();
	}


	private void OnEnable()
	{
		if (playerControls == null)
		{
			playerControls = new PlayerControls();

			playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>(); //컴포넌트 화면에 표시
			playerControls.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();
		}

		playerControls.Enable();//보이게함
	}

	private void OnDisable()
	{
		playerControls.Disable();
	}

	public void HandleAllInputs()
	{
		HandleMovementInput();
		//HandleJumpingInput
		//HandleActionInput
	}

	private void HandleMovementInput()
	{
		verticalInput = movementInput.y;
		horizontalInput = movementInput.x;
		moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
		animatorManager.UpdateAnimatorValues(0, moveAmount);

		cameraInputY = cameraInput.y;
		cameraInputX = cameraInput.x;
	}
}
