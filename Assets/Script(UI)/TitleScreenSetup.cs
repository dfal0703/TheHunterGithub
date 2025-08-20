using UnityEngine;
using UnityEngine.UI;

public class TitleScreenSetup : MonoBehaviour
{
    [Header("Title Settings")]
    public Color titleColor = Color.white;
    public Color titleColorBlack = Color.black;
    public Color buttonColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);

    [Header("Background Settings")]
    [SerializeField] private Sprite backgroundSprite;

    [Header("Title Image Settings")]
    public Sprite myTitleSprite;

    private bool isCreated = false;

    void Start()
    {
        if (!isCreated)
        {
            CreateUI();
            isCreated = true;
        }
    }

    public void CreateUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("TitleCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        var eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            eventSystem = esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // 타이틀 패널
        GameObject titlePanel = CreatePanel("TitlePanel", canvas.transform);
        ApplyBackground(titlePanel);

        // 옵션 패널
        GameObject optionPanel = CreatePanel("OptionPanel", canvas.transform);
        optionPanel.SetActive(false);
        ApplyBackground(optionPanel);

        // 서브 패널 3개 + 감도 패널
        GameObject soundPanel = CreatePanel("SoundPanel", canvas.transform);
        soundPanel.SetActive(false);
        ApplyBackground(soundPanel);

        GameObject keyboardPanel = CreatePanel("KeyboardPanel", canvas.transform);
        keyboardPanel.SetActive(false);
        ApplyBackground(keyboardPanel);

        GameObject descriptionPanel = CreatePanel("DescriptionPanel", canvas.transform);
        descriptionPanel.SetActive(false);
        ApplyBackground(descriptionPanel);

        GameObject sensitivityPanel = CreatePanel("SensitivityPanel", canvas.transform);
        sensitivityPanel.SetActive(false);
        ApplyBackground(sensitivityPanel);

        // 타이틀 이미지
        CreateImage("TitleImage", titlePanel.transform, myTitleSprite, new Vector2(0, 200), new Vector2(900, 225));

        // 타이틀 버튼
        Button startButton = CreateButton("StartButton", titlePanel.transform, "START GAME", new Vector2(0, 50), buttonColor);
        Button optionButton = CreateButton("OptionButton", titlePanel.transform, "OPTIONS", new Vector2(0, -20), buttonColor);
        Button quitButton = CreateButton("QuitButton", titlePanel.transform, "QUIT", new Vector2(0, -90), buttonColor);

        // 옵션 패널 버튼
        CreateText("OptionsTitle", optionPanel.transform, "OPTIONS", 48, titleColor, new Vector2(0, 200), new Vector2(400, 100));
        Button soundButton = CreateButton("SoundButton", optionPanel.transform, "Sound", new Vector2(0, 50), buttonColor);
        Button sensitivityButton = CreateButton("SensitivityButton", optionPanel.transform, "Sensitivity", new Vector2(0, -20), buttonColor);
        Button keyboardButton = CreateButton("KeyboardButton", optionPanel.transform, "Keyboard", new Vector2(0, -90), buttonColor);
        Button descriptionButton = CreateButton("DescriptionButton", optionPanel.transform, "Guide", new Vector2(0, -160), buttonColor);
        Button optionBackButton = CreateButton("OptionBackButton", optionPanel.transform, "BACK", new Vector2(0, -230), buttonColor);

        // 서브 패널 내용
        CreateText("SoundTitle", soundPanel.transform, "Sound Settings", 48, titleColor, new Vector2(0, 150), new Vector2(400, 80));
        Slider volumeSlider = CreateSlider("VolumeSlider", soundPanel.transform, new Vector2(0, 50));
        CreateText("VolumeLabel", soundPanel.transform, "Master Volume", 24, titleColorBlack, new Vector2(0, 90), new Vector2(300, 40));
        Button soundBackButton = CreateButton("SoundBackButton", soundPanel.transform, "BACK", new Vector2(0, -100), buttonColor);

        CreateText("KeyboardTitle", keyboardPanel.transform, "Keyboard Controls", 48, titleColor, new Vector2(0, 150), new Vector2(400, 80));
        CreateMultilineText("KeyboardDesc", keyboardPanel.transform,
            "W A S D  : Move\nShift : Sprint\nSpace : Roll \nE : Use Potion\nLeft Click : Attack -> RightClick : Combo Attack\nesc : Press 2 sec to Quick Game Quit\n" +
            " ~ (`) : Press 2 sec to Quick Game Restart",
            24, titleColorBlack, new Vector2(0, 0), new Vector2(500, 200));
        Button keyboardBackButton = CreateButton("KeyboardBackButton", keyboardPanel.transform, "BACK", new Vector2(0, -200), buttonColor);

        CreateText("Guide", descriptionPanel.transform, "Guide", 48, titleColor, new Vector2(0, 150), new Vector2(400, 80));
        CreateMultilineText("DescriptionText", descriptionPanel.transform,
            "The Hunter는 10분에 제한시간 내에 몬스터를 사냥해야 하는 헌팅 게임입니다.\n" +
            "먼저, 키보드 옵션을 읽어보세요.\n\n" +
            "이 게임의 핵심은 몬스터의 패턴 파악과 치고 빠지는 전투입니다.\n" +
            "좌클릭 혹은 좌클릭 이후 우클릭으로 콤보공격을 통해 몬스터에게 데미지를 입히고,\n" +
            "뒤로 물러나거나 구르기의 무적 시간을 이용해 회피하는 등 몬스터의 공격을 피하세요.\n\n" +
            "노란색의 스테미나바는 구르기와 달리기를 통해 소진되며, 자동으로 회복됩니다. 모두 소진시 탈진됩니다.\n" +
            "초록색의 체력바는 몬스터에게 피격시 소진됩니다. 모두 소진시 게임오버이며, 포션을 사용해 회복하세요.\n" +
            "왼쪽위의 시계는 10분의 제한시간입니다. 제한시간이 지나면 게임오버입니다.\n" +
            "몬스터의 체력은 1200입니다. 이를 모두 소진시키면 클리어입니다.\n",
            24, titleColorBlack, new Vector2(-200, 0), new Vector2(500, 200));
        Button descriptionBackButton = CreateButton("DescriptionBackButton", descriptionPanel.transform, "BACK", new Vector2(0, -400), buttonColor);

        CreateText("SensitivityTitle", sensitivityPanel.transform, "Camera Sensitivity", 48, titleColor, new Vector2(0, 150), new Vector2(400, 80));
        Slider lookSlider = CreateSlider("LookSlider", sensitivityPanel.transform, new Vector2(0, 50));
        CreateText("LookLabel", sensitivityPanel.transform, "Look Speed", 24, titleColorBlack, new Vector2(0, 90), new Vector2(300, 40));
        Slider pivotSlider = CreateSlider("PivotSlider", sensitivityPanel.transform, new Vector2(0, -50));
        CreateText("PivotLabel", sensitivityPanel.transform, "Pivot Speed", 24, titleColorBlack, new Vector2(0, -20), new Vector2(300, 40));
        Button sensitivityBackButton = CreateButton("SensitivityBackButton", sensitivityPanel.transform, "BACK", new Vector2(0, -130), buttonColor);

        // 기존값 불러오기
        lookSlider.value = PlayerPrefs.GetFloat("CameraLookSpeed", 0.03f);
        pivotSlider.value = PlayerPrefs.GetFloat("CameraPivotSpeed", 0.03f);
        volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = volumeSlider.value;

        // TitleScreenManager 연결
        TitleScreenManager manager = titlePanel.AddComponent<TitleScreenManager>();
        manager.titlePanel = titlePanel;
        manager.optionPanel = optionPanel;
        manager.soundPanel = soundPanel;
        manager.keyboardPanel = keyboardPanel;
        manager.descriptionPanel = descriptionPanel;
        manager.sensitivityPanel = sensitivityPanel;

        manager.startButton = startButton;
        manager.optionButton = optionButton;
        manager.quitButton = quitButton;
        manager.optionBackButton = optionBackButton;

        manager.soundButton = soundButton;
        manager.keyboardButton = keyboardButton;
        manager.descriptionButton = descriptionButton;
        manager.sensitivityButton = sensitivityButton;

        manager.soundBackButton = soundBackButton;
        manager.keyboardBackButton = keyboardBackButton;
        manager.descriptionBackButton = descriptionBackButton;
        manager.sensitivityBackButton = sensitivityBackButton;

        manager.lookSlider = lookSlider;
        manager.pivotSlider = pivotSlider;

        // 사운드 슬라이더 이벤트
        volumeSlider.onValueChanged.AddListener((value) =>
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value); // 값 저장
        });
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;
        volumeSlider.value = savedVolume;
    }

    GameObject CreatePanel(string name, Transform parent)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        CanvasGroup cg = panel.AddComponent<CanvasGroup>();
        cg.interactable = true;
        cg.blocksRaycasts = true;

        Image img = panel.AddComponent<Image>();
        img.color = Color.white;

        return panel;
    }

    void CreateText(string name, Transform parent, string text, int fontSize, Color color, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;

        Text txt = go.AddComponent<Text>();
        txt.text = text;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    void CreateMultilineText(string name, Transform parent, string text, int fontSize, Color color, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;

        Text txt = go.AddComponent<Text>();
        txt.text = text;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = TextAnchor.UpperLeft;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
    }

    Button CreateButton(string name, Transform parent, string buttonText, Vector2 anchoredPos, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(200, 60);
        rt.anchoredPosition = anchoredPos;

        Image img = go.AddComponent<Image>();
        img.color = color;

        Button btn = go.AddComponent<Button>();
        btn.interactable = true;
        img.raycastTarget = true;

        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);
        RectTransform txtRt = textGO.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        Text txt = textGO.AddComponent<Text>();
        txt.text = buttonText;
        txt.fontSize = 24;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return btn;
    }

    Slider CreateSlider(string name, Transform parent, Vector2 anchoredPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 30);
        rt.anchoredPosition = anchoredPos;

        Slider slider = go.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        GameObject background = new GameObject("Background");
        background.transform.SetParent(go.transform, false);
        RectTransform bgRt = background.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0.3f, 0.3f, 0.3f, 0.6f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        RectTransform fillRt = fillArea.AddComponent<RectTransform>();
        fillRt.anchorMin = new Vector2(0, 0.25f);
        fillRt.anchorMax = new Vector2(1, 0.75f);
        fillRt.offsetMin = new Vector2(10, 0);
        fillRt.offsetMax = new Vector2(-10, 0);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillImgRt = fill.AddComponent<RectTransform>();
        fillImgRt.anchorMin = Vector2.zero;
        fillImgRt.anchorMax = Vector2.one;
        fillImgRt.offsetMin = Vector2.zero;
        fillImgRt.offsetMax = Vector2.zero;
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.1f, 0.6f, 0.9f, 0.8f);

        slider.fillRect = fillImgRt;

        GameObject handleSlideArea = new GameObject("Handle Slide Area");
        handleSlideArea.transform.SetParent(go.transform, false);
        RectTransform handleAreaRt = handleSlideArea.AddComponent<RectTransform>();
        handleAreaRt.anchorMin = Vector2.zero;
        handleAreaRt.anchorMax = Vector2.one;
        handleAreaRt.offsetMin = new Vector2(10, 0);
        handleAreaRt.offsetMax = new Vector2(-10, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleSlideArea.transform, false);
        RectTransform handleRt = handle.AddComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(20, 40);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(1f, 1f, 1f, 0.9f);

        slider.targetGraphic = handleImage;
        slider.handleRect = handleRt;

        return slider;
    }

    private void ApplyBackground(GameObject panel)
    {
        if (backgroundSprite != null)
        {
            Image img = panel.GetComponent<Image>();
            img.sprite = backgroundSprite;
            img.color = Color.white;
            img.type = Image.Type.Sliced;
        }
    }

    void CreateImage(string name, Transform parent, Sprite sprite, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
    }
}
