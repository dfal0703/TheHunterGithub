using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;
    public Sprite gameOverSprite;
    public TimerUI timerUI;           // TimerUI 참조
    public AudioClip gameOverBGM;     // 게임 오버 시 재생할 BGM
    public static bool IsGameOver = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowGameOver()
    {
        IsGameOver = true; // 게임오버 플래그 설정
        // 1. 게임 정지
        Time.timeScale = 0f;

        // --- 게임오버 시 마우스 커서 보이게 ---
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // 2. 기존 BGM 중지 및 게임오버 BGM 재생
        GameBGM gameBGMObj = FindObjectOfType<GameBGM>();
        if (gameBGMObj != null)
        {
            gameBGMObj.Stop(); // 기존 게임 BGM 중지

            if (gameOverBGM != null)
            {
                AudioSource bgmSource = gameBGMObj.GetComponent<AudioSource>();
                bgmSource.clip = gameOverBGM;
                bgmSource.loop = true;
                bgmSource.volume = 0.3f;
                bgmSource.Play();
            }
        }

        // 3. Canvas 생성
        GameObject canvasObj = new GameObject("GameOverCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // 4. 중앙 이미지
        GameObject imageObj = new GameObject("GameOverImage", typeof(RectTransform), typeof(Image));
        imageObj.transform.SetParent(canvasObj.transform, false);
        Image image = imageObj.GetComponent<Image>();
        image.sprite = gameOverSprite;
        image.color = Color.white;

        RectTransform imgRect = imageObj.GetComponent<RectTransform>();
        imgRect.anchorMin = new Vector2(0.5f, 0.5f);
        imgRect.anchorMax = new Vector2(0.5f, 0.5f);
        imgRect.pivot = new Vector2(0.5f, 0.5f);
        imgRect.sizeDelta = new Vector2(1000, 500);
        imgRect.anchoredPosition = Vector2.zero;

        // 5. Retry 버튼
        GameObject buttonObj = new GameObject("RetryButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObj.transform.SetParent(canvasObj.transform, false);
        RectTransform btnRect = buttonObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.sizeDelta = new Vector2(200, 60);
        btnRect.anchoredPosition = new Vector2(0, -300);

        Image btnImage = buttonObj.GetComponent<Image>();
        btnImage.color = Color.gray;

        Button retryButton = buttonObj.GetComponent<Button>();
        retryButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            IsGameOver = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });

        // Retry 버튼 텍스트
        GameObject textObj = new GameObject("RetryText");
        textObj.transform.SetParent(buttonObj.transform, false);
        RectTransform txtRect = textObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        Text buttonText = textObj.AddComponent<Text>();
        buttonText.text = "Retry";
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 24;
        buttonText.alignment = TextAnchor.MiddleCenter;
        buttonText.color = Color.white;

        // --- Timer Text 생성 (하단 중앙) ---
        if (timerUI != null)
        {
            GameObject timerObj = new GameObject("TimerText", typeof(RectTransform), typeof(Text));
            timerObj.transform.SetParent(canvasObj.transform, false);

            RectTransform timerRect = timerObj.GetComponent<RectTransform>();
            timerRect.anchorMin = new Vector2(0.5f, 0f);
            timerRect.anchorMax = new Vector2(0.5f, 0f);
            timerRect.pivot = new Vector2(0.5f, 0f);
            timerRect.anchoredPosition = new Vector2(0, 50);
            timerRect.sizeDelta = new Vector2(400, 50);

            Text timerText = timerObj.GetComponent<Text>();
            timerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            timerText.fontSize = 28;
            timerText.alignment = TextAnchor.MiddleCenter;
            timerText.color = Color.white;

            // timeOver가 true면 "TIME OVER!", 아니면 currentTime 표시
            if (timerUI.timeOver)
                timerText.text = "TIME OVER!";
            else
            {
                int minutes = Mathf.FloorToInt(timerUI.currentTime / 60f);
                int seconds = Mathf.FloorToInt(timerUI.currentTime % 60f);
                timerText.text = string.Format("Time : {0:00}:{1:00}", minutes, seconds); // 02:30 형식
            }
        }

    }
}
