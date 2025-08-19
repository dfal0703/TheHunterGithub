using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraManager : MonoBehaviour
{
    InputManager inputManager;

    public Transform targetTransform;   // 따라갈 타겟
    public Transform cameraPivot;       // 카메라 피벗
    private float defaultPosition;      // 기본 z축 거리
    public Transform cameraTransform;   // 실제 카메라
    public LayerMask collisonLayers;    // 충돌 레이어

    private Vector3 cameraFollowVelocity = Vector3.zero;
    private Vector3 cameraVectorPosition;

    public float cameraCollisionOffSet = 0.4f;   // 카메라 충돌 시 튕김
    public float minimumCollisionOffSet = 0.5f;  // 최소 거리
    public float cameraCollisonRadius = 2f;      // 충돌 구 반지름
    public float cameraFollowSpeed = 0.2f;       // 따라가는 속도

    public float cameraLookSpeed = 0.03f;        // 카메라 회전 속도
    public float cameraPivotSpeed = 0.03f;       // 카메라 상하 회전 속도

    public float lookAngle;     // 수평 회전
    public float pivotAngle;    // 수직 회전
    public float minimumPivotAngle = -35f;
    public float maximumPivotAngle = 35f;

    private void Awake()
    {
        cameraLookSpeed = PlayerPrefs.GetFloat("CameraLookSpeed", 0.03f);
        cameraPivotSpeed = PlayerPrefs.GetFloat("CameraPivotSpeed", 0.03f);
        inputManager = FindAnyObjectByType<InputManager>();
        targetTransform = FindAnyObjectByType<PlayerManager>().transform;
        cameraTransform = Camera.main.transform;
        defaultPosition = cameraTransform.localPosition.z;
    }

    public void HandleAllCameraMovement()
    {
        FollowTarget();
        RotateCamera();
        HandleCameraCollision();
    }

    private void FollowTarget()
    {
        float heightOffset = 4.0f;
        Vector3 followTarget = targetTransform.position + new Vector3(0, heightOffset, 0);
        Vector3 targetPosition = Vector3.SmoothDamp(
            transform.position,
            followTarget,
            ref cameraFollowVelocity,
            cameraFollowSpeed);
        transform.position = targetPosition;
    }

    private void RotateCamera()
    {
        if (GameOverManager.IsGameOver || GameClearManager.IsGameClear) return;

        lookAngle += inputManager.cameraInputX * cameraLookSpeed;
        pivotAngle -= inputManager.cameraInputY * cameraPivotSpeed;
        pivotAngle = Mathf.Clamp(pivotAngle, minimumPivotAngle, maximumPivotAngle);

        Vector3 rotation = Vector3.zero;
        rotation.y = lookAngle;
        transform.rotation = Quaternion.Euler(rotation);

        rotation = Vector3.zero;
        rotation.x = pivotAngle;
        cameraPivot.localRotation = Quaternion.Euler(rotation);
    }

    private void HandleCameraCollision()
    {
        float targetPosition = defaultPosition;
        RaycastHit hit;

        Vector3 direction = cameraTransform.position - cameraPivot.position;
        direction.Normalize();

        if (Physics.SphereCast(cameraPivot.position, cameraCollisonRadius, direction, out hit, Mathf.Abs(defaultPosition), collisonLayers))
        {
            float distance = Vector3.Distance(cameraPivot.position, hit.point);
            targetPosition = -(distance - cameraCollisionOffSet);
        }

        if (Mathf.Abs(targetPosition) < minimumCollisionOffSet)
            targetPosition = -minimumCollisionOffSet;

        cameraVectorPosition.z = Mathf.Lerp(cameraTransform.localPosition.z, targetPosition, 0.2f);
        cameraTransform.localPosition = cameraVectorPosition;
    }

    // -----------------------------
    // 감도 슬라이더에서 값을 안전하게 변경하는 함수
    public void SetCameraLookSpeed(float value)
    {
        cameraLookSpeed = value;
        PlayerPrefs.SetFloat("CameraLookSpeed", value); // 저장
    }

    public void SetCameraPivotSpeed(float value)
    {
        cameraPivotSpeed = value;
        PlayerPrefs.SetFloat("CameraPivotSpeed", value); // 저장
    }
}
