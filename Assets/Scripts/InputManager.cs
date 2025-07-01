using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InputManager : MonoBehaviour
{
	public PlayerControls playerControls;

	public Vector2 movementInput;
	public Vector2 cameraInput;

	public float cameraInputX;
	public float cameraInputY;

	public float verticalInput;
	public float horizontalInput;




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

		cameraInputY = cameraInput.y;
		cameraInputX = cameraInput.x;
	}
}
