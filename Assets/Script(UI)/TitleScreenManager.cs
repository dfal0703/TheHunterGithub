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
    public AudioClip titleSoundClip;

    private GameBGM gameBGMPlayer; // 게임 BGM 재생 전용 스크립트
    private AudioSource audioSource; // 사운드 재생용 AudioSource

    public void OnLookSliderChanged(float value)
    {
        CameraManager cam = FindObjectOfType<CameraManager>();
        if (cam != null) cam.SetCameraLookSpeed(value);
    }

    public void OnPivotSliderChanged(float value)
    {
        CameraManager cam = FindObjectOfType<CameraManager>();
        if (cam != null) cam.SetCameraPivotSpeed(value);
    }

    public void OnVolumeSliderChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }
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

        // AudioSource 초기화
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = titleSoundClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        Time.timeScale = 0f;

        if (audioSource != null && titleSoundClip != null)
        {
            audioSource.volume = 0.65f;
            audioSource.Play();
        }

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

        ShowTitle();
        HideOptions();
        HideAllSubPanels();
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
        GameObject bgmObject = GameObject.Find("TitleEx");
        AudioSource bgmAudio = bgmObject?.GetComponent<AudioSource>();
        startButton.interactable = false;
        yield return new WaitForSecondsRealtime(1f);

        float uiFadeDuration = 3f;
        float elapsedUI = 0f;
        float elapsedBGM = 0f;
        float startVolume = (audioSource != null) ? audioSource.volume : 0.65f;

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
        if (bgmObject != null) Destroy(bgmObject);

        Time.timeScale = 1f;
        HideTitle();
        inputManager?.ClearAllInputs();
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

