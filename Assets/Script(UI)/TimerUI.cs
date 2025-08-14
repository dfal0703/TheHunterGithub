using UnityEngine;

public class TimerUI : MonoBehaviour
{
    public RectTransform Timer_niddle; // 초침 이미지
    public float totalTime = 600f;     // 50분 = 3000초
    public float currentTime = 0f;
    public bool timeOver = false;

    private bool gameOverTriggered = false; // 한 번만 게임오버 화면 띄우기

    void Update()
    {
        if (timeOver) return;

        // 경과 시간 증가
        currentTime += Time.deltaTime;

        // 초침 회전 계산
        float normalizedTime = currentTime / totalTime; // 0~1
        float angle = -normalizedTime * 360f; // 시계 방향 회전

        // 초침 회전 적용
        Timer_niddle.localRotation = Quaternion.Euler(0, 0, angle);

        // 시간 초과 처리
        if (currentTime >= totalTime)
        {
            timeOver = true;
            Debug.Log("타임 오버!");

            // 게임오버 화면 띄우기 (한 번만)
            if (!gameOverTriggered)
            {
                GameOverManager gom = FindObjectOfType<GameOverManager>();
                if (gom != null)
                    gom.ShowGameOver();
                gameOverTriggered = true;
            }
        }
    }
}
