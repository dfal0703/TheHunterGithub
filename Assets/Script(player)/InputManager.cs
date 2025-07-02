using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InputManager : MonoBehaviour// input 시스템 관련 관리.
{
	public PlayerControls playerControls;
	PlayerLocomotion playerLocomotion;
	AnimatorManager animatorManager;

	public Vector2 movementInput;
	public Vector2 cameraInput;

	public float moveAmount;

	public float cameraInputX;//카메라 x축 입력
	public float cameraInputY;//카메라 y축 입력

	public float verticalInput;//카메라 수직회전
	public float horizontalInput;//카메라 수평회전

	public bool b_Input;//달리기 액션 맵 "B"


	private void Awake()
	{
		animatorManager = GetComponent<AnimatorManager>();//필수로 넣어야됨. 컴포넌트 가져오기
		playerLocomotion = GetComponent<PlayerLocomotion>();
	}


	private void OnEnable()
	{
		if (playerControls == null)
		{
			playerControls = new PlayerControls();

			playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>(); //컴포넌트 화면에 표시
			playerControls.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();

			playerControls.PlayerActions.B.performed += i => b_Input = true;//달리기 실행
			playerControls.PlayerActions.B.canceled += i => b_Input = false;//달리기 정지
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
		HandleSprintingInput();
		//HandleJumpingInput
		//HandleActionInput
	}

	private void HandleMovementInput()
	{
		verticalInput = movementInput.y;
		horizontalInput = movementInput.x;

		cameraInputY = cameraInput.y;
		cameraInputX = cameraInput.x;

		moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
		animatorManager.UpdateAnimatorValues(0, moveAmount,playerLocomotion.isSprinting);
	}

	private void HandleSprintingInput()
	{
		if (b_Input&&moveAmount>0.5f)
		{
			playerLocomotion.isSprinting = true;
		}
		else
		{
			playerLocomotion.isSprinting = false;
		}
	}
}
