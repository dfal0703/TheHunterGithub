using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleScreenManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject titlePanel;
    public GameObject optionPanel;

    public GameObject soundPanel;
    public GameObject keyboardPanel;
    public GameObject descriptionPanel;

    [Header("Title Buttons")]
    public Button startButton;
    public Button optionButton;
    public Button quitButton;

    [Header("Option Buttons")]
    public Button optionBackButton;

    public Button soundButton;
    public Button keyboardButton;
    public Button descriptionButton;

    [Header("Sub Option Back Buttons")]
    public Button soundBackButton;
    public Button keyboardBackButton;
    public Button descriptionBackButton;

    [Header("Game Settings")]
    public string gameSceneName = "SampleScene";
    public InputManager inputManager;

    private CanvasGroup titleCanvasGroup;

    void Start()
    {
        Time.timeScale = 0f;

        // CanvasGroup 컴포넌트 가져오기 또는 추가
        if (titlePanel != null)
        {
            titleCanvasGroup = titlePanel.GetComponent<CanvasGroup>();
            if (titleCanvasGroup == null)
            {
                titleCanvasGroup = titlePanel.AddComponent<CanvasGroup>();
                titleCanvasGroup.alpha = 1f;
                titleCanvasGroup.interactable = true;
                titleCanvasGroup.blocksRaycasts = true;
            }
        }

        // 버튼 이벤트 연결
        startButton.onClick.AddListener(() => StartCoroutine(FadeOutAndStartGame()));
        optionButton.onClick.AddListener(ShowOptions);
        quitButton.onClick.AddListener(QuitGame);

        optionBackButton.onClick.AddListener(HideOptions);

        soundButton.onClick.AddListener(() => ShowSubPanel(soundPanel));
        keyboardButton.onClick.AddListener(() => ShowSubPanel(keyboardPanel));
        descriptionButton.onClick.AddListener(() => ShowSubPanel(descriptionPanel));

        soundBackButton.onClick.AddListener(() => HideSubPanel(soundPanel));
        keyboardBackButton.onClick.AddListener(() => HideSubPanel(keyboardPanel));
        descriptionBackButton.onClick.AddListener(() => HideSubPanel(descriptionPanel));

        ShowTitle();
        HideOptions();
        HideAllSubPanels();
    }

    void Awake()
    {
        if (inputManager == null)
        {
            inputManager = FindObjectOfType<InputManager>();
            if (inputManager == null)
            {
                Debug.LogError("InputManager not found in scene!");
            }
        }
    }

    void ShowTitle() => SetPanelActive(titlePanel, true);
    void HideTitle()
    {
        SetPanelActive(titlePanel, false);

    }

    void ShowOptions()
    {
        SetPanelActive(optionPanel, true);
        HideTitle();
    }

    void HideOptions()
    {
        SetPanelActive(optionPanel, false);
        ShowTitle();
    }

    void ShowSubPanel(GameObject subPanel)
    {
        SetPanelActive(subPanel, true);
        SetPanelActive(optionPanel, false);
    }

    void HideSubPanel(GameObject subPanel)
    {
        SetPanelActive(subPanel, false);
        SetPanelActive(optionPanel, true);
    }

    void HideAllSubPanels()
    {
        SetPanelActive(soundPanel, false);
        SetPanelActive(keyboardPanel, false);
        SetPanelActive(descriptionPanel, false);
    }

    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
            panel.SetActive(active);
    }

    IEnumerator FadeOutAndStartGame()
    {
        // Start 버튼 중복 클릭 방지
        startButton.interactable = false;

        // 페이드 시작 전 1초 대기 (실시간)
        yield return new WaitForSecondsRealtime(1f);
        float duration = 3f;
        float elapsed = 0f;
       
        while (elapsed < duration)
        {
            if (inputManager != null)
            {
                inputManager.ClearAllInputs();
            }
            elapsed += Time.unscaledDeltaTime;
            if (titleCanvasGroup != null)
            {
                titleCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                // 페이드 중에는 입력 차단
                titleCanvasGroup.interactable = false;
                titleCanvasGroup.blocksRaycasts = false;
            }
            yield return null;
        }
        // 페이드 완료 후 게임 재개 및 씬 전환
        Time.timeScale = 1f;
        HideTitle();

        // 씬 전환 주석 해제 시 씬 전환 실행
        // SceneManager.LoadScene(gameSceneName);

        Debug.Log("Title screen faded out. Game started!");
       
        Debug.Log("Fade finished. inputManager is null? " + (inputManager == null));
        if (inputManager != null)
        {
            inputManager.ClearAllInputs();
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit button clicked!");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
