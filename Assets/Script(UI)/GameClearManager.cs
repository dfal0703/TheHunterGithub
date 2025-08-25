using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameClearManager : MonoBehaviour
{
    public static GameClearManager Instance;
    public Sprite gameClearSprite;    // 중앙 이미지 (게임 클리어)
    public TimerUI timerUI;           // TimerUI 참조
    public AudioClip gameClearBGM;    // 게임 클리어 시 재생할 BGM
    public static bool IsGameClear = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowGameClear()
    {
        IsGameClear = true;
        // 1. 게임 정지
        Time.timeScale = 0f;

        // --- 게임 클리어 시 마우스 커서 보이게 ---
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 2. 기존 BGM 중지 및 게임클리어 BGM 재생
        GameBGM gameBGMObj = FindObjectOfType<GameBGM>();
        if (gameBGMObj != null)
        {
            gameBGMObj.Stop();

            if (gameClearBGM != null)
            {
                AudioSource bgmSource = gameBGMObj.GetComponent<AudioSource>();
                bgmSource.clip = gameClearBGM;
                bgmSource.loop = true;
                bgmSource.volume = 0.4f;
                bgmSource.Play();
            }
        }

        // 3. Canvas 생성
        GameObject canvasObj = new GameObject("GameClearCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // 4. 중앙 이미지
        GameObject imageObj = new GameObject("GameClearImage", typeof(RectTransform), typeof(Image));
        imageObj.transform.SetParent(canvasObj.transform, false);
        Image image = imageObj.GetComponent<Image>();
        image.sprite = gameClearSprite;
        image.color = Color.white;

        RectTransform imgRect = imageObj.GetComponent<RectTransform>();
        imgRect.anchorMin = new Vector2(0.5f, 0.5f);
        imgRect.anchorMax = new Vector2(0.5f, 0.5f);
        imgRect.pivot = new Vector2(0.5f, 0.5f);
        imgRect.sizeDelta = new Vector2(1000, 500);
        imgRect.anchoredPosition = Vector2.zero;

        // 5. Retry 버튼 (원하면 "Next Stage"로 변경 가능)
        GameObject buttonObj = new GameObject("RestartButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObj.transform.SetParent(canvasObj.transform, false);
        RectTransform btnRect = buttonObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.sizeDelta = new Vector2(200, 60);
        btnRect.anchoredPosition = new Vector2(0, -300);

        Image btnImage = buttonObj.GetComponent<Image>();
        btnImage.color = Color.gray;

        Button restartButton = buttonObj.GetComponent<Button>();
        restartButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            IsGameClear = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });

        // 버튼 텍스트
        GameObject textObj = new GameObject("RestartText");
        textObj.transform.SetParent(buttonObj.transform, false);
        RectTransform txtRect = textObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        Text buttonText = textObj.AddComponent<Text>();
        buttonText.text = "RESTART";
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

        
            int minutes = Mathf.FloorToInt(timerUI.currentTime / 60f);
            int seconds = Mathf.FloorToInt(timerUI.currentTime % 60f);
            timerText.text = string.Format("Time : {0:00}:{1:00}", minutes, seconds); // 00:00형식 시간표시

        }
    }
}
