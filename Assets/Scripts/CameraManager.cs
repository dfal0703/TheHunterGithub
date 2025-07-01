using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class CameraManager : MonoBehaviour
{
	InputManager inputManager;


	public Transform targetTransform;   //the object the camera will follow
	public Transform cameraPivot;       //The object the camera uses to pivot(look up and down)
	private float defaultPosition;      //기본위치(카메라에서 사용)
	public Transform cameraTransform;   //실제 카메라 오브젝트의 위치
	public LayerMask collisonLayers;	//카메라와 충돌시키기를 원하는 레이어
	private Vector3 cameraFollowVelocity = Vector3.zero;
	private Vector3 cameraVectorPosition;	//카메라의 벡터위치

	public float cameraCollisionOffSet = 0.4f;  //카메라 충돌시 얼마나 튕겨나갈지?
	public float minimumCollisionOffSet = 0.5f;	//위에거 최소제한
	public float cameraCollisonRadius = 2;		//카메라 충돌 반지름 설정
	public float cameraFollowSpeed = 0.2f;		//카메라 따라가는 속도
	public float cameraLookSpeed = 0.03f;		//카메라 돌아가는 속도
	public float cameraPivotSpeed = 0.03f;

	public float lookAngle;		//카메라 수직 회전
	public float pivotAngle;    //카메라 수평 회전
	public float minimumPivotAngle = -35;//최소 상하 회전제한
	public float maximumPivotAngle = 35;//최대 상하 회전제한

	private void Awake()
	{
		inputManager = FindAnyObjectByType<InputManager>();//뭔지 잘 모름..
		targetTransform = FindAnyObjectByType<PlayerManager>().transform;//뭔지 잘 모름..
		//duplicated 때문에 FindObjectOfType 대신 FindAnyObjectByType 사용
		cameraTransform = Camera.main.transform;

		defaultPosition = -5.3f;//카메라의 z축 거리. (뒤쪽)
		cameraTransform.localPosition = new Vector3(0, 0, defaultPosition);
		cameraPivot.localPosition = new Vector3(0, 1.5f, 0);

	}

	public void HandleAllCameraMovement()//따라가기와 방향돌리기 통합
	{
		FollowTarget();
		RotateCamera();
		HandleCameraCollision();
	}

	private void FollowTarget()//타켓 따라가기
	{
		float heightOffset = 4.0f; // 플레이어보다 4 위
		Vector3 followTarget = targetTransform.position + new Vector3(0, heightOffset, 0);

		Vector3 targetPosition = Vector3.SmoothDamp(
			transform.position,
			followTarget,
			ref cameraFollowVelocity,
			cameraFollowSpeed);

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

	private void HandleCameraCollision()
{
    float targetPosition = defaultPosition;
    RaycastHit hit;

    // 카메라 피벗 → 실제 카메라 방향 벡터 계산
    Vector3 direction = cameraTransform.position - cameraPivot.position;
    direction.Normalize();

    // 충돌 감지 (스피어캐스트)
    if (Physics.SphereCast(
        cameraPivot.position,              // 시작점
        cameraCollisonRadius,              // 구의 반지름
        direction,                         // 방향
        out hit,                           // 충돌 정보 저장
        Mathf.Abs(defaultPosition),        // 최대 거리 (카메라 거리)
        collisonLayers))                   // 충돌 레이어
    {
        float distance = Vector3.Distance(cameraPivot.position, hit.point);
        targetPosition = -(distance - cameraCollisionOffSet); //  음수 방향으로 이동
    }
    else
    {
        targetPosition = defaultPosition; // 충돌 없음 >기본 위치 유지
    }

    // 너무 가까이 붙는 것 방지
    if (Mathf.Abs(targetPosition) < minimumCollisionOffSet)
    {
        targetPosition = -minimumCollisionOffSet; //  항상 음수로 유지
    }

    // 카메라 z 위치 보간(?) 이동
    Vector3 currentLocalPosition = cameraTransform.localPosition;
    currentLocalPosition.z = Mathf.Lerp(cameraTransform.localPosition.z, targetPosition, 0.2f);
    cameraTransform.localPosition = currentLocalPosition;
	}
}
