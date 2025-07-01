using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class CameraManager : MonoBehaviour
{
	InputManager inputManager;


	public Transform targetTransform;   //the object the camera will follow
	public Transform cameraPivot;		//The object the camera uses to pivot(look up and down)
	private Vector3 cameraFollowVelocity = Vector3.zero;

	public float cameraFollowSpeed = 0.2f;//카메라 따라가는 속도
	public float cameraLookSpeed = 0.03f;//카메라 돌아가는 속도
	public float cameraPivotSpeed = 0.03f;

	public float lookAngle;		//Camera Looking Up And Down
	public float pivotAngle;    //Camera Looking left and down
	public float minimumPivotAngle = -35;//상하 회전제한
	public float maximumPivotAngle = 35;//상하 회전제한

	private void Awake()
	{
		inputManager = FindAnyObjectByType<InputManager>();
		targetTransform = FindAnyObjectByType<PlayerManager>().transform;
		//duplicated 때문에 FindObjectOfType 대신 FindAnyObjectByType 사용
	}

	public void HandleAllCameraMovement()//따라가기와 방향돌리기 통합
	{
		FollowTarget();
		RotateCamera();
	}

	private void FollowTarget()//타켓 따라가기
	{
		Vector3 targetPosition=Vector3.SmoothDamp
			(transform.position,targetTransform.position, ref cameraFollowVelocity, cameraFollowSpeed);

		transform.position = targetPosition;
	}

	private void RotateCamera()//카메라 방향 돌리기
	{
		lookAngle = lookAngle + (inputManager.cameraInputX * cameraLookSpeed);
		pivotAngle=pivotAngle- (inputManager.cameraInputY * cameraPivotSpeed);
		pivotAngle = Mathf.Clamp(pivotAngle, minimumPivotAngle, maximumPivotAngle);//상하 회전제한

		Vector3 rotation = Vector3.zero;
		rotation.y = lookAngle;
		Quaternion targetRotation = Quaternion.Euler(rotation);
		transform.rotation = targetRotation;

		rotation = Vector3.zero;
		rotation.x = pivotAngle;
		targetRotation = Quaternion.Euler(rotation);
		cameraPivot.localRotation = targetRotation;
	}
}
