using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsUIManager : MonoBehaviour
{
    public static SettingsUIManager Instance { get; private set; }

    [Header("Colors")]
    // Reference Image Colors - #b11b31 Theme
    private readonly Color headerColor = new Color32(177, 27, 49, 255); // Red/Crimson (#b11b31)
    private readonly Color bodyColor = new Color32(100, 15, 30, 255);     // Dark Red (#660f1e)
    private readonly Color greenBtnColor = new Color32(177, 27, 49, 255); // Button Crimson (#b11b31)
    private readonly Color cyanBtnColor = new Color32(200, 50, 70, 255);   // Lighter Red (#c83246)
    private readonly Color toggleOnColor = new Color32(177, 27, 49, 255); // Toggle Crimson (#b11b31)
    private readonly Color toggleOffColor = new Color32(180, 180, 180, 255); // Gray Off

    [Header("UI Assets")]
    public Sprite closeButtonIcon; // Assign close button icon in Inspector

    private GameObject settingsPanel;
    private Transform contentContainer;
    private TMP_FontAsset mainFont;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Try to find font from resources or existing UI
        TextMeshProUGUI tmp = FindFirstObjectByType<TextMeshProUGUI>();
        if (tmp != null) mainFont = tmp.font;

        BuildSettingsMenu();
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        Debug.Log("[SettingsUIManager] ShowSettings() called!");
        
        // Lazy Init: If panel is missing, try to build it now
        if (settingsPanel == null)
        {
            Debug.Log("[SettingsUIManager] Panel is null, building now...");
            BuildSettingsMenu();
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            settingsPanel.transform.localScale = Vector3.one * 0.8f;
            // Ensure it's on top
            settingsPanel.transform.SetAsLastSibling();
            StartCoroutine(SimpleTween.Scale(settingsPanel.transform, Vector3.one, 0.2f, true));
            Debug.Log("[SettingsUIManager] Settings panel opened successfully!");
        }
        else
        {
            Debug.LogError("[SettingsUIManager] Failed to build Settings Panel! Check Canvas.");
        }
    }

    public void HideSettings()
    {
        if (settingsPanel != null)
        {
            StartCoroutine(SimpleTween.Scale(settingsPanel.transform, Vector3.zero, 0.15f, true, () =>
            {
                settingsPanel.SetActive(false);
            }));
        }
    }

    private void BuildSettingsMenu()
    {
        // 1. Main Canvas & Panel Setup
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("[SettingsUIManager] No Canvas found! Creating temporary canvas...");
            GameObject canvasObj = new GameObject("SettingsCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999; 
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            DontDestroyOnLoad(canvasObj);
        }

        settingsPanel = new GameObject("PremiumSettingsPanel");
        settingsPanel.transform.SetParent(canvas.transform, false);
        
        // Background Image (Rounded Rectangle Mockup)
        Image panelImg = settingsPanel.AddComponent<Image>();
        panelImg.color = bodyColor;
        panelImg.type = Image.Type.Sliced; 
        
        RectTransform panelRt = settingsPanel.GetComponent<RectTransform>();
        // Increased Size for better visibility
        panelRt.sizeDelta = new Vector2(800, 1000); 
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = Vector2.zero;

        // Outline
        Outline outline = settingsPanel.AddComponent<Outline>();
        outline.effectColor = new Color(1, 1, 1, 0.5f);
        outline.effectDistance = new Vector2(4, -4);

        // 2. Header
        CreateHeader(panelRt);

        // 3. Content Body
        GameObject bodyObj = new GameObject("BodyContent");
        bodyObj.transform.SetParent(panelRt, false);
        RectTransform bodyRt = bodyObj.AddComponent<RectTransform>();
        bodyRt.anchorMin = Vector2.zero;
        bodyRt.anchorMax = Vector2.one;
        bodyRt.offsetMin = new Vector2(40, 40); // Increased Padding
        bodyRt.offsetMax = new Vector2(-40, -120); 

        VerticalLayoutGroup vlg = bodyObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 30; // Increased Spacing
        vlg.childControlHeight = false;
        vlg.childForceExpandHeight = false;
        vlg.childAlignment = TextAnchor.UpperCenter;

        contentContainer = bodyObj.transform;

        // 4. Create Rows (Simplified)
        // Sound Toggle
        CreateToggleRow("Sound", "🔊", true, (val) => {
            Debug.Log("Sound: " + val);
            // Link to AudioManager if needed
        });
        
        // BGM Toggle
        CreateToggleRow("BGM", "🎵", true, (val) => {
            Debug.Log("BGM: " + val);
            // Link to AudioManager if needed
        });
        
        // Vibration Toggle
        CreateToggleRow("Vibration", "📳", true, (val) => {
            Debug.Log("Vibration: " + val);
            // Link to Haptic Feedback if needed
        });
        
        CreateSeparator();

        // Home Button
        CreateButtonRow("Home", "🏠", "Back", greenBtnColor, () => {
            HideSettings();
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        });

        // Replay Button
        CreateButtonRow("Replay", "🔄", "Play", greenBtnColor, () => {
            HideSettings();
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        });
    }

    private void CreateHeader(Transform parent)
    {
        GameObject headerObj = new GameObject("Header");
        headerObj.transform.SetParent(parent, false);
        Image headerImg = headerObj.AddComponent<Image>();
        headerImg.color = headerColor;

        RectTransform rt = headerObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.sizeDelta = new Vector2(0, 90);
        rt.anchoredPosition = Vector2.zero;

        // Title
        TextMeshProUGUI title = new GameObject("Title").AddComponent<TextMeshProUGUI>();
        title.transform.SetParent(headerObj.transform, false);
        title.text = "Settings";
        title.fontSize = 42;
        title.color = Color.white;
        title.alignment = TextAlignmentOptions.Center;
        title.fontStyle = FontStyles.Bold;
        if (mainFont != null) title.font = mainFont;
        title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -5);

        // Close Button (Icon)
        GameObject closeBtnObj = new GameObject("CloseBtn");
        closeBtnObj.transform.SetParent(headerObj.transform, false);
        RectTransform closeRt = closeBtnObj.AddComponent<RectTransform>();
        closeRt.anchorMin = new Vector2(1, 0.5f);
        closeRt.anchorMax = new Vector2(1, 0.5f);
        closeRt.sizeDelta = new Vector2(135, 135); // Boyutu ayarla (piksel)
        closeRt.anchoredPosition = new Vector2(-40, 0);

        // Image component for icon
        Image closeImg = closeBtnObj.AddComponent<Image>();
        
        if (closeButtonIcon != null)
        {
            closeImg.sprite = closeButtonIcon;
            closeImg.type = Image.Type.Simple;
            closeImg.preserveAspect = true;
            closeImg.raycastTarget = true;
            
            Debug.Log("[SettingsUIManager] Icon Sprite: " + closeButtonIcon.name);
            Debug.Log("[SettingsUIManager] Icon Texture: " + closeButtonIcon.texture.width + "x" + closeButtonIcon.texture.height);
            Debug.Log("[SettingsUIManager] Icon Rect: " + closeButtonIcon.rect);
            
            // Keep size at 35x35
            closeImg.preserveAspect = true;
            
            Debug.Log("[SettingsUIManager] Close button size: " + closeRt.sizeDelta);
            Debug.Log("[SettingsUIManager] Close button icon loaded successfully!");
        }
        else
        {
            Debug.LogError("[SettingsUIManager] Close button icon is NULL!");
        }
        closeImg.color = Color.white;

        Button btn = closeBtnObj.AddComponent<Button>();
        btn.interactable = true;
        btn.targetGraphic = closeImg;
        btn.onClick.AddListener(HideSettings);
        
        Debug.Log("[SettingsUIManager] Close button initialized with click listener");
    }

    private void CreateToggleRow(string label, string icon, bool initialValue, System.Action<bool> onValueChanged)
    {
        GameObject row = CreateBaseRow("Row_" + label);
        
        // Icon + Label Container
        CreateIconLabel(row.transform, icon, label);

        // Toggle Switch
        GameObject toggleObj = new GameObject("Toggle");
        toggleObj.transform.SetParent(row.transform, false);
        RectTransform toggleRt = toggleObj.AddComponent<RectTransform>();
        toggleRt.anchorMin = new Vector2(1, 0.5f);
        toggleRt.anchorMax = new Vector2(1, 0.5f);
        toggleRt.sizeDelta = new Vector2(100, 50);
        toggleRt.anchoredPosition = new Vector2(-70, 0);

        Image bg = toggleObj.AddComponent<Image>();
        bg.color = initialValue ? toggleOnColor : toggleOffColor;

        // Handle
        GameObject handleObj = new GameObject("Handle");
        handleObj.transform.SetParent(toggleObj.transform, false);
        Image handleImg = handleObj.AddComponent<Image>();
        handleImg.color = Color.white;
        RectTransform handleRt = handleObj.GetComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(40, 40);
        float onX = 25;
        float offX = -25;
        handleRt.anchoredPosition = new Vector2(initialValue ? onX : offX, 0);

        // Button Component for interaction
        Button btn = toggleObj.AddComponent<Button>();
        bool state = initialValue;
        btn.onClick.AddListener(() => {
            state = !state;
            bg.color = state ? toggleOnColor : toggleOffColor;
            handleRt.anchoredPosition = new Vector2(state ? onX : offX, 0);
            onValueChanged?.Invoke(state);
        });
    }

    private void CreateButtonRow(string label, string icon, string btnText, Color btnColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject row = CreateBaseRow("Row_" + label);

        // Icon + Label
        CreateIconLabel(row.transform, icon, label);

        // Action Button
        GameObject actionBtnObj = new GameObject("ActionBtn");
        actionBtnObj.transform.SetParent(row.transform, false);
        RectTransform btnRt = actionBtnObj.AddComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(1, 0.5f);
        btnRt.anchorMax = new Vector2(1, 0.5f);
        btnRt.sizeDelta = new Vector2(140, 50);
        btnRt.anchoredPosition = new Vector2(-90, 0); // Padding right

        Image btnImg = actionBtnObj.AddComponent<Image>();
        btnImg.color = btnColor;

        TextMeshProUGUI btnTmp = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        btnTmp.transform.SetParent(actionBtnObj.transform, false);
        btnTmp.text = btnText;
        btnTmp.fontSize = 24;
        btnTmp.color = Color.white;
        btnTmp.alignment = TextAlignmentOptions.Center;
        btnTmp.fontStyle = FontStyles.Bold;
        if (mainFont != null) btnTmp.font = mainFont;
        btnTmp.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        btnTmp.GetComponent<RectTransform>().anchorMin = Vector2.zero;
        btnTmp.GetComponent<RectTransform>().anchorMax = Vector2.one;

        Button button = actionBtnObj.AddComponent<Button>();
        button.onClick.AddListener(onClick);
    }

    private GameObject CreateBaseRow(string name)
    {
        GameObject row = new GameObject(name);
        row.transform.SetParent(contentContainer, false);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.preferredHeight = 80;
        le.preferredWidth = 500;
        
        // Background line (optional, maybe distinct color or line)
        Image img = row.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0.05f); // Very faint white overlay

        return row;
    }

    private void CreateIconLabel(Transform parent, string icon, string label)
    {
        // Icon
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(parent, false);
        RectTransform iconRt = iconObj.AddComponent<RectTransform>();
        iconRt.anchorMin = new Vector2(0, 0.5f);
        iconRt.anchorMax = new Vector2(0, 0.5f);
        iconRt.sizeDelta = new Vector2(50, 50);
        iconRt.anchoredPosition = new Vector2(40, 0);

        TextMeshProUGUI iconTxt = iconObj.AddComponent<TextMeshProUGUI>();
        iconTxt.text = icon;
        iconTxt.fontSize = 32;
        iconTxt.alignment = TextAlignmentOptions.Center;

        // Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(parent, false);
        RectTransform labelRt = labelObj.AddComponent<RectTransform>();
        labelRt.anchorMin = new Vector2(0, 0.5f);
        labelRt.anchorMax = new Vector2(0, 0.5f);
        labelRt.sizeDelta = new Vector2(200, 50);
        labelRt.anchoredPosition = new Vector2(180, 0);

        TextMeshProUGUI labelTxt = labelObj.AddComponent<TextMeshProUGUI>();
        labelTxt.text = label;
        labelTxt.fontSize = 28;
        labelTxt.color = Color.white;
        labelTxt.alignment = TextAlignmentOptions.Left;
        labelTxt.fontStyle = FontStyles.Bold;
        if (mainFont != null) labelTxt.font = mainFont;
    }

    private void CreateSeparator()
    {
        GameObject sep = new GameObject("Separator");
        sep.transform.SetParent(contentContainer, false);
        LayoutElement le = sep.AddComponent<LayoutElement>();
        le.preferredHeight = 2;
        le.preferredWidth = 480;
        
        Image img = sep.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0.2f);
    }
}
