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
    public GameObject sensitivityPanel; // 새로 추가: 감도 조절 패널

    [Header("Title Buttons")]
    public Button startButton;
    public Button optionButton;
    public Button quitButton;

    [Header("Option Buttons")]
    public Button optionBackButton;
    public Button sensitivityButton; // 새로 추가: 감도 버튼

    public Button soundButton;
    public Button keyboardButton;
    public Button descriptionButton;

    [Header("Sub Option Back Buttons")]
    public Button soundBackButton;
    public Button keyboardBackButton;
    public Button descriptionBackButton;
    public Button sensitivityBackButton; // 새로 추가: 감도 패널 뒤로가기

    [Header("Game Settings")]
    public string gameSceneName = "SampleScene";
    public InputManager inputManager;
    public CameraManager cameraManager; // 감도 조절 연동용

    [Header("Sensitivity Slider")]
    public Slider lookSlider;
    public Slider pivotSlider;

    private CanvasGroup titleCanvasGroup;

    [Header("BGM Settings")]
    public float bgmFadeDuration = 3f; // BGM이 사라지는 시간 (초)

    private GameBGM gameBGMPlayer; // 타이틀/게임 BGM 모두 관리

    void Awake()
    {
        gameBGMPlayer = FindObjectOfType<GameBGM>();
        if (gameBGMPlayer == null) Debug.LogError("GameBGM 컴포넌트를 가진 오브젝트를 찾지 못했습니다!");

        if (inputManager == null)
        {
            inputManager = FindObjectOfType<InputManager>();
            if (inputManager == null) Debug.LogError("InputManager not found in scene!");
        }

        if (cameraManager == null)
        {
            cameraManager = FindObjectOfType<CameraManager>();
            if (cameraManager == null) Debug.LogError("CameraManager not found in scene!");
        }
    }

    void Start()
    {
        Time.timeScale = 0f;
        // --- 타이틀 화면에서는 마우스 커서 보이게 ---
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 마스터 볼륨 불러오기
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;

        // 타이틀 BGM 재생
        if (gameBGMPlayer != null)
        {
            gameBGMPlayer.PlayTitleBgm();
            // 타이틀 BGM 볼륨 적용
            AudioSource bgmAudio = gameBGMPlayer.GetAudioSource();
            if (bgmAudio != null)
                bgmAudio.volume = savedVolume; // 저장된 볼륨 반영
        }

        // CanvasGroup 초기화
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
        sensitivityButton.onClick.AddListener(() => ShowSubPanel(sensitivityPanel));

        soundBackButton.onClick.AddListener(() => HideSubPanel(soundPanel));
        keyboardBackButton.onClick.AddListener(() => HideSubPanel(keyboardPanel));
        descriptionBackButton.onClick.AddListener(() => HideSubPanel(descriptionPanel));
        sensitivityBackButton.onClick.AddListener(() => HideSubPanel(sensitivityPanel));

        // 슬라이더 값 초기화
        if (cameraManager != null)
        {
            lookSlider.value = cameraManager.cameraLookSpeed;
            pivotSlider.value = cameraManager.cameraPivotSpeed;
        }

        lookSlider.onValueChanged.AddListener((value) => cameraManager.SetCameraLookSpeed(value));
        pivotSlider.onValueChanged.AddListener((value) => cameraManager.SetCameraPivotSpeed(value));

        // 볼륨 슬라이더 초기값 적용
        Slider volumeSlider = soundPanel?.GetComponentInChildren<Slider>();
        if (volumeSlider != null)
            volumeSlider.value = savedVolume;

        ShowTitle();
        HideOptions();
        HideAllSubPanels();
    }


    public void OnLookSliderChanged(float value)
    {
        if (cameraManager != null) cameraManager.SetCameraLookSpeed(value);
    }

    public void OnPivotSliderChanged(float value)
    {
        if (cameraManager != null) cameraManager.SetCameraPivotSpeed(value);
    }

    public void OnVolumeSliderChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    void ShowTitle() => SetPanelActive(titlePanel, true);
    void HideTitle() => SetPanelActive(titlePanel, false);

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
        SetPanelActive(sensitivityPanel, false);
    }

    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null) panel.SetActive(active);
    }

    IEnumerator FadeOutAndStartGame()
    {
        startButton.interactable = false;
        yield return new WaitForSecondsRealtime(1f);

        float uiFadeDuration = 3f;
        float elapsedUI = 0f;
        float elapsedBGM = 0f;

        AudioSource bgmAudio = gameBGMPlayer?.GetAudioSource();
        float startVolume = (bgmAudio != null) ? bgmAudio.volume : 0.65f;

        while (elapsedUI < uiFadeDuration || elapsedBGM < bgmFadeDuration)
        {
            inputManager?.ClearAllInputs();

            if (elapsedUI < uiFadeDuration)
            {
                elapsedUI += Time.unscaledDeltaTime;
                if (titleCanvasGroup != null)
                {
                    titleCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedUI / uiFadeDuration);
                    titleCanvasGroup.interactable = false;
                    titleCanvasGroup.blocksRaycasts = false;
                }
            }

            if (bgmAudio != null && elapsedBGM < bgmFadeDuration)
            {
                elapsedBGM += Time.unscaledDeltaTime;
                bgmAudio.volume = Mathf.Lerp(startVolume, 0f, elapsedBGM / bgmFadeDuration);
            }

            yield return null;
        }

        if (bgmAudio != null && bgmAudio.isPlaying) bgmAudio.Stop();

        Time.timeScale = 1f;
        HideTitle();
        inputManager?.ClearAllInputs();
        // --- 여기서 커서 잠금 ---
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // 게임 BGM 재생
        gameBGMPlayer?.PlayGameBgm();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
