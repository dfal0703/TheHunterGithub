using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour//플레이어 관련 관리
{
	InputManager inputManager;
	CameraManager cameraManager;
	PlayerLocomotion playerLocomotion;


	private void Awake()
	{
		inputManager = GetComponent<InputManager>();
		cameraManager = FindAnyObjectByType<CameraManager>();
			//duplicated 때문에 FindObjectOfType 대신 FindAnyObjectByType 사용
		playerLocomotion = GetComponent<PlayerLocomotion>();
	}

	private void Update()
	{
		inputManager.HandleAllInputs();
	}

	private void FixedUpdate()
	{
		playerLocomotion.HandleAllMovement();
	}

	private void LateUpdate()
	{
		cameraManager.HandleAllCameraMovement();
	}

}
