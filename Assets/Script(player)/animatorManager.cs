using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AnimatorManager : MonoBehaviour
{
    Animator animator; // Animator 컴포넌트 참조
    int horizontal;    // Hash for "Horizontal" 파라미터
    int vertical;      // Hash for "Vertical" 파라미터

    private void Awake()
    {
        animator = GetComponent<Animator>(); // Animator 컴포넌트 할당
        horizontal = Animator.StringToHash("Horizontal"); // 파라미터 문자열을 Hash로 변환
        vertical = Animator.StringToHash("Vertical");
    }

    // 애니메이터 파라미터 업데이트 함수
    // isForcedWalk가 true이면 무조건 walk 애니메이션 재생
    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting, bool isForcedWalk = false)
    {
        float snappedHorizontal;
        float snappedVertical;

        #region Snapped Horizontal
        if (horizontalMovement > 0 && horizontalMovement < 0.55f)
            snappedHorizontal = 0.5f;
        else if (horizontalMovement > 0.55f)
            snappedHorizontal = 1;
        else if (horizontalMovement < 0 && horizontalMovement > -0.55f)
            snappedHorizontal = -0.5f;
        else if (horizontalMovement < -0.55f)
            snappedHorizontal = -1;
        else
            snappedHorizontal = 0;
        #endregion

        #region Snapped Vertical
        if (verticalMovement > 0 && verticalMovement < 0.55f)
            snappedVertical = 0.5f;
        else if (verticalMovement > 0.55f)
            snappedVertical = 1;
        else if (verticalMovement < 0 && verticalMovement > -0.55f)
            snappedVertical = -0.5f;
        else if (verticalMovement < -0.55f)
            snappedVertical = -1;
        else
            snappedVertical = 0;
        #endregion

        // Sprint 상태
        if (isSprinting)
        {
            snappedHorizontal = horizontalMovement;
            snappedVertical = 2;
        }

        // 강제 걷기 상태일 경우: 입력이 없으면 idle로
        if (isForcedWalk)
        {
            if (Mathf.Approximately(verticalMovement, 0f) && Mathf.Approximately(horizontalMovement, 0f))
            {
                snappedVertical = 0f; // Idle
            }
            else
            {
                snappedVertical = 0.5f; // Walk
            }
        }

        // 애니메이션 파라미터 적용
        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);
    }
}