using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickOptionManager : MonoBehaviour
{
    [Header("키 누름 지속 시간 설정")]
    public float holdDuration = 1f; // 2초

    private float escHoldTime = 0f;
    private float tildeHoldTime = 0f;

    void Update()
    {
        // --- ESC 키 감지 ---
        if (Input.GetKey(KeyCode.Escape))
        {
            escHoldTime += Time.unscaledDeltaTime; // 게임이 정지되어도 감지
            if (escHoldTime >= holdDuration)
            {
                Debug.Log("ESC 2초 유지: 게임 종료");
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false; // 에디터용
#else
                Application.Quit(); // 빌드용
#endif
            }
        }
        else
        {
            escHoldTime = 0f; // 키를 떼면 초기화
        }

        // --- (~) 틸드 키 감지 ---
        if (Input.GetKey(KeyCode.BackQuote)) // 틸드(~) 키
        {
            tildeHoldTime += Time.unscaledDeltaTime;
            if (tildeHoldTime >= holdDuration)
            {
                Debug.Log("~ 2초 유지: 게임 재시작");
                Time.timeScale = 1f; // 혹시 멈춰있다면 다시
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        else
        {
            tildeHoldTime = 0f;
        }
    }
}
