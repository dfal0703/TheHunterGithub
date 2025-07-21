using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour//플레이어 관련 관리
{
	InputManager inputManager;
	CameraManager cameraManager;
	PlayerLocomotion playerLocomotion;


	void Awake()
	{
		inputManager = GetComponent<InputManager>();
		cameraManager = FindAnyObjectByType<CameraManager>();
		playerLocomotion = GetComponent<PlayerLocomotion>();

		var playerDamaged = GetComponent<PlayerDamaged>();
		if (playerLocomotion != null && playerDamaged != null)
		{
			playerLocomotion.playerDamaged = playerDamaged;
		}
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
