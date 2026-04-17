using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Oyun içi UI elemanlarını (Combo, Highscore, Game Over) yönetir.
/// Ayarlar butonu ve ilgili tasarım mantığı tamamen kaldırılmıştır.
/// </summary>
public class InGameUIManager : MonoBehaviour
{
    public static InGameUIManager Instance { get; private set; }

    [Header("Variables")]
    [SerializeField] private IntegerVariable scoreVariable;
    [SerializeField] private IntegerVariable highscoreVariable;

    [Header("Colors (Premium Theme)")]
    private readonly Color headerColor = new Color32(177, 27, 49, 255); // Crimson
    private readonly Color bodyColor = new Color32(100, 15, 30, 255);   // Dark Red
    private readonly Color greenBtnColor = new Color32(177, 27, 49, 255); // Crimson Button
    private readonly Color adBtnColor = new Color32(40, 180, 180, 255);   // Cyan for Ad

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    [Header("UI Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Custom Assets")]
    [Tooltip("Butonun arkasındaki kırmızı kare/yuvarlak resim")]
    [SerializeField] private Sprite buttonSprite;
    [Tooltip("Ayarlar ikonunun (dişli çark) resmi")]
    [SerializeField] private Sprite gearIconSprite;

    [Header("UI References")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private TextMeshProUGUI soundButtonText;

    [Header("Scaling Settings")]
    [SerializeField] private float settingsButtonSize = 135f;
    [SerializeField] private float settingsIconSize = 135f;

    [Header("HUD Effects")]
    [SerializeField] private GameObject comboTextPrefab;
    [SerializeField] private Transform effectContainer;

    [Header("Managers")]
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GridManager gridManager;
    private IAdManager adManager;
    private int reviveCount = 0;

    private void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        
        ApplySettingsButtonStyle(); // Görünümü uygula
        SetupListeners();
        UpdateSoundUI();
        // Oyun içi sahnede kamera arkaplanını kırmızı tona ayarla
        if (Camera.main != null)
        {
            Debug.Log($"[InGameUIManager] Camera before change: clearFlags={Camera.main.clearFlags}, bg={Camera.main.backgroundColor}");
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.45f, 0.08f, 0.08f, 1f); // sıcak kırmızı tonu
            // Also ensure any Skybox / URP additional camera data does not override this
            RenderSettings.skybox = null;
            var addComp = Camera.main.GetComponent("UniversalAdditionalCameraData");
            if (addComp != null)
            {
                var t = addComp.GetType();
                var bgProp = t.GetProperty("backgroundType");
                if (bgProp != null)
                {
                    try {
                        var enumVal = System.Enum.Parse(bgProp.PropertyType, "SolidColor");
                        bgProp.SetValue(addComp, enumVal);
                    } catch {}
                }
                var colorProp = t.GetProperty("backgroundColor");
                if (colorProp != null)
                {
                    try { colorProp.SetValue(addComp, Camera.main.backgroundColor); } catch {}
                }
            }
            Debug.Log($"[InGameUIManager] Camera after change: clearFlags={Camera.main.clearFlags}, bg={Camera.main.backgroundColor}");
        }
    }

    public void ApplySettingsButtonStyle()
    {
        if (settingsButton == null)
        {
            Debug.LogError("[InGameUIManager] settingsButton is NULL! Check Inspector assignment!");
            return;
        }

        Debug.Log("[InGameUIManager] Styling settings button...");

        // 1. Arka Plan (Button Image) - Transparent yap (sadece icon göster)
        Image btnImg = settingsButton.GetComponent<Image>();
        if (btnImg != null)
        {
            btnImg.color = new Color(1, 1, 1, 0); // Tamamen transparan arka plan
            btnImg.raycastTarget = true; // Button kendisi raycast almalı
            Debug.Log("[InGameUIManager] Button Image raycastTarget: " + btnImg.raycastTarget);
        }
        
        // LayoutElement ekle - boyutu kesin set et, Layout Group'ları bypass et
        LayoutElement layoutElement = settingsButton.GetComponent<LayoutElement>();
        if (layoutElement == null)
        {
            layoutElement = settingsButton.gameObject.AddComponent<LayoutElement>();
        }
        layoutElement.preferredWidth = settingsButtonSize;
        layoutElement.preferredHeight = settingsButtonSize;

        // 2. İkon (Child Icon Image)
        Transform iconTrans = settingsButton.transform.Find("Icon");
        if (iconTrans != null && gearIconSprite != null)
        {
            Image iconImg = iconTrans.GetComponent<Image>();
            if (iconImg != null)
            {
                iconImg.sprite = gearIconSprite;
                iconImg.color = Color.white;
                iconImg.enabled = true;
                iconImg.raycastTarget = true; // Icon da raycast alabilsin
            }
            
            // Icon boyutu ayarla
            RectTransform iconRect = iconTrans.GetComponent<RectTransform>();
            if (iconRect != null)
            {
                iconRect.sizeDelta = new Vector2(settingsIconSize, settingsIconSize);
            }
            Debug.Log("[InGameUIManager] Icon configured successfully");
        }
        else
        {
            Debug.LogWarning("[InGameUIManager] Icon child not found or gearIconSprite is null!");
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetupListeners()
    {
        if (settingsButton != null) 
        { 
            settingsButton.onClick.RemoveListener(OpenSettings); 
            settingsButton.onClick.AddListener(OpenSettings);
            Debug.Log("[InGameUIManager] Settings button listener added!");
        }
        else
        {
            Debug.LogError("[InGameUIManager] settingsButton is NULL in SetupListeners!");
        }

        if (closeButton != null) { closeButton.onClick.RemoveListener(CloseSettings); closeButton.onClick.AddListener(CloseSettings); }
        if (restartButton != null) { restartButton.onClick.RemoveListener(RestartGame); restartButton.onClick.AddListener(RestartGame); }
        if (mainMenuButton != null) { mainMenuButton.onClick.RemoveListener(GoToMainMenu); mainMenuButton.onClick.AddListener(GoToMainMenu); }
        if (soundButton != null) { soundButton.onClick.RemoveListener(ToggleSound); soundButton.onClick.AddListener(ToggleSound); }
    }

    public void OpenSettings()
    {
        Debug.Log("[InGameUIManager] OpenSettings() called!");
        
        if (SettingsUIManager.Instance != null)
        {
            Debug.Log("[InGameUIManager] Calling SettingsUIManager.ShowSettings()");
            SettingsUIManager.Instance.ShowSettings();
            Time.timeScale = 0f;
            return;
        }

        Debug.Log("[InGameUIManager] SettingsUIManager.Instance is NULL!");
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ToggleSound()
    {
        if (audioManager == null) audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.ToggleMute();
            UpdateSoundUI();
        }
    }

    private void UpdateSoundUI()
    {
        if (audioManager == null) audioManager = FindFirstObjectByType<AudioManager>();
        if (soundButtonText != null && audioManager != null)
        {
            soundButtonText.text = audioManager.IsMuted() ? "SOUND: OFF" : "SOUND: ON";
        }
    }

    public void ShowCombo(int count, Vector3 position)
    {
        if (comboTextPrefab == null) return;
        GameObject go = Instantiate(comboTextPrefab, effectContainer != null ? effectContainer : transform);
        go.transform.position = position + Vector3.up * 0.5f;
        TextMeshProUGUI tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = count > 1 ? $"COMBO x{count}!" : "LINE CLEAR!";
            tmp.color = GetComboColor(count);
        }
    }

    public void ShowGameOver()
    {
        // Rebuild or refresh checking ad limit
        if (gameOverPanel != null)
        {
            Destroy(gameOverPanel);
            gameOverPanel = null;
        }

        BuildPremiumGameOverPanel();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            gameOverPanel.transform.SetAsLastSibling();

            // Subtle animation
            gameOverPanel.transform.localScale = Vector3.one * 0.7f;
            StartCoroutine(SimpleTween.Scale(gameOverPanel.transform, Vector3.one, 0.25f, true));

            UpdateGameOverScores();
        }
    }

    private void UpdateGameOverScores()
    {
        if (gameOverPanel == null) return;
        TextMeshProUGUI[] texts = gameOverPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var t in texts)
        {
            string n = t.gameObject.name.ToLower();
            if (n == "finalscore") 
            {
                if (scoreVariable != null) t.text = "SCORE: " + scoreVariable.Value.ToString();
            }
            else if (n == "highscore")
            {
                if (highscoreVariable != null) t.text = "BEST: " + highscoreVariable.Value.ToString();
            }
        }
    }

    private void BuildPremiumGameOverPanel()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        gameOverPanel = new GameObject("PremiumGameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        
        Image panelImg = gameOverPanel.AddComponent<Image>();
        panelImg.color = bodyColor;
        
        RectTransform panelRt = gameOverPanel.GetComponent<RectTransform>();
        panelRt.sizeDelta = new Vector2(850, 950);
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = Vector2.zero;
        
        // Add a subtle shadow/dimmer behind the panel
        GameObject dimmer = new GameObject("Dimmer");
        dimmer.transform.SetParent(gameOverPanel.transform, false);
        dimmer.transform.SetAsFirstSibling();
        Image dimImg = dimmer.AddComponent<Image>();
        dimImg.color = new Color(0, 0, 0, 0.75f);
        RectTransform dimRt = dimmer.GetComponent<RectTransform>();
        dimRt.anchorMin = new Vector2(-5, -5); dimRt.anchorMax = new Vector2(6, 6); // Cover everything

        // Header
        GameObject headerObj = new GameObject("Header");
        headerObj.transform.SetParent(panelRt, false);
        Image headerImg = headerObj.AddComponent<Image>();
        headerImg.color = headerColor;
        RectTransform hRt = headerObj.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0, 1); hRt.anchorMax = new Vector2(1, 1);
        hRt.pivot = new Vector2(0.5f, 1); hRt.sizeDelta = new Vector2(0, 100);
        hRt.anchoredPosition = Vector2.zero;

        TextMeshProUGUI title = new GameObject("Title").AddComponent<TextMeshProUGUI>();
        title.transform.SetParent(headerObj.transform, false);
        title.text = "GAME OVER";
        title.fontSize = 60; title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;
        title.enableWordWrapping = false;
        ApplyPremiumTextOutline(title, Color.black, 0.2f);
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = Vector2.zero; titleRt.anchorMax = Vector2.one;
        titleRt.sizeDelta = Vector2.zero;

        // Scores Container
        GameObject scoreCont = new GameObject("Scores");
        scoreCont.transform.SetParent(panelRt, false);
        RectTransform scRt = scoreCont.AddComponent<RectTransform>();
        scRt.anchorMin = new Vector2(0, 0.45f); scRt.anchorMax = new Vector2(1, 0.85f);
        scRt.offsetMin = new Vector2(50, 0); scRt.offsetMax = new Vector2(-50, 0);
        
        VerticalLayoutGroup vlg = scoreCont.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.spacing = 10;

        TextMeshProUGUI scoreTxt = new GameObject("FinalScore").AddComponent<TextMeshProUGUI>();
        scoreTxt.transform.SetParent(scRt, false);
        scoreTxt.fontSize = 90; scoreTxt.fontStyle = FontStyles.Bold;
        scoreTxt.alignment = TextAlignmentOptions.Center;
        scoreTxt.color = Color.white;
        scoreTxt.enableWordWrapping = false;
        ApplyPremiumTextOutline(scoreTxt, new Color(0, 0, 0, 0.4f), 0.12f);

        TextMeshProUGUI highTxt = new GameObject("HighScore").AddComponent<TextMeshProUGUI>();
        highTxt.transform.SetParent(scRt, false);
        highTxt.fontSize = 45; highTxt.fontStyle = FontStyles.Bold;
        highTxt.alignment = TextAlignmentOptions.Center;
        highTxt.color = new Color(1, 0.85f, 0.2f); // Gold
        highTxt.enableWordWrapping = false;
        ApplyPremiumTextOutline(highTxt, new Color(0.3f, 0.2f, 0, 0.4f), 0.1f);

        // Buttons Container
        GameObject btnCont = new GameObject("Buttons");
        btnCont.transform.SetParent(panelRt, false);
        RectTransform bRt = btnCont.AddComponent<RectTransform>();
        bRt.anchorMin = Vector2.zero; bRt.anchorMax = new Vector2(1, 0.45f);
        bRt.offsetMin = new Vector2(50, 50); bRt.offsetMax = new Vector2(-50, 0);

        // Conditional Buttons based on Ad Limit
        if (reviveCount < 3)
        {
            GameObject adBtnObj = CreateStyledButton("WatchAdBtn", $"CONTINUE ({3 - reviveCount} REMAINING)", adBtnColor, bRt);
            adBtnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 110);
            adBtnObj.GetComponent<Button>().onClick.AddListener(WatchAdToContinue);

            GameObject menuBtnObj = CreateStyledButton("MenuBtn", "MAIN MENU", greenBtnColor, bRt);
            menuBtnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -60);
            menuBtnObj.GetComponent<Button>().onClick.AddListener(GoToMainMenu);
        }
        else
        {
            // Limit reached: Only Menu Button, Centered
            GameObject menuBtnObj = CreateStyledButton("MenuBtn", "NO MORE CONTINUES - MAIN MENU", greenBtnColor, bRt);
            menuBtnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 30);
            menuBtnObj.GetComponent<Button>().onClick.AddListener(GoToMainMenu);
        }
        
        gameOverPanel.SetActive(false);
    }

    private GameObject CreateStyledButton(string name, string text, Color color, Transform parent)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        Image img = btnObj.AddComponent<Image>();
        img.color = color;
        
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(650, 130);
        
        TextMeshProUGUI tmp = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        tmp.transform.SetParent(btnObj.transform, false);
        tmp.text = text;
        tmp.fontSize = 34; tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.rectTransform.anchorMin = Vector2.zero; tmp.rectTransform.anchorMax = Vector2.one;
        tmp.rectTransform.sizeDelta = Vector2.zero;
        
        ApplyPremiumTextOutline(tmp, new Color(0, 0, 0, 0.3f), 0.1f);

        btnObj.AddComponent<Button>();
        return btnObj;
    }

    private void ApplyPremiumTextOutline(TextMeshProUGUI text, Color outlineColor, float width)
    {
        text.outlineWidth = width;
        text.outlineColor = outlineColor;
        // TextMeshPro usually needs font material settings for premium shadows, 
        // but simple outline + bold is a good start. 
        // We can also add a Shadow component.
        text.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.5f);
    }

    public void WatchAdToContinue()
    {
        if (reviveCount >= 3) 
        {
            Debug.Log("[InGameUIManager] Reklam sınırı doldu.");
            return;
        }

        if (adManager == null) adManager = FindFirstObjectByType<SimulatedAdManager>(); // Fallback

        if (adManager != null && adManager.IsAdReady())
        {
            adManager.ShowRewardedAd(() => {
                // Reward logic moved to callback
                if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
                if (gridManager != null)
                {
                    gridManager.ClearForContinue();
                    reviveCount++;
                    
                    // Hide UI and Resume
                    if (gameOverPanel != null) gameOverPanel.SetActive(false);
                    Time.timeScale = 1f;
                    
                    // Refresh placeability
                    var spawner = FindFirstObjectByType<ShapeSpawner>();
                    if (spawner != null) spawner.Invoke("CheckGameOver", 0.1f);
                }
            });
        }
        else
        {
            Debug.LogWarning("[InGameUIManager] Reklam hazır değil!");
        }
    }

    private Color GetComboColor(int combo)
    {
        if (combo <= 1) return Color.white;
        if (combo == 2) return Color.yellow;
        if (combo == 3) return Color.orange;
        return Color.red;
    }
}
