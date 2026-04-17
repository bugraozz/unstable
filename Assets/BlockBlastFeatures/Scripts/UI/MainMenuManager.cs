using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Ana menü yöneticisi. Classic ve Balance oyun modlarını başlatır.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button classicButton;
    [SerializeField] private Button balanceButton;
    [SerializeField] private Button soundButton;
    
    [Header("Premium Visuals")]
    [SerializeField] private Sprite backgroundSprite; 
    [SerializeField] private Sprite roundedSprite;
    [SerializeField] private Sprite settingsButtonSprite;
    [SerializeField] private Sprite settingsIconSprite;
    [SerializeField] private TMP_FontAsset buttonFont;

    [Header("Settings")]
    [SerializeField] private string gameplaySceneName = "SampleScene";
    [SerializeField] private string balanceSceneName = "BalanceScene";
    [SerializeField] private float settingsButtonSize = 135f;

    private Button settingsButton;

    private void Start()
    {
        SetupLayoutContainer();
        SetupSettingsButton();
        
        // Ensure Settings Manager exists
        if (FindFirstObjectByType<SettingsUIManager>() == null)
        {
            GameObject settingsMgr = new GameObject("SettingsUIManager");
            settingsMgr.AddComponent<SettingsUIManager>();
            DontDestroyOnLoad(settingsMgr); // Keep across scenes
        }
        
        // Buton event'lerini bağla
        if (classicButton != null)
        {
            SetupPremiumClassicButton();
            classicButton.onClick.AddListener(OnClassicButtonPressed);
        }
        


        if (balanceButton != null)
        {
            SetupPremiumBalanceButton();
            balanceButton.onClick.AddListener(OnBalanceButtonPressed);
        }

        if (soundButton != null)
        {
            SetupPremiumSoundButton();
            soundButton.onClick.AddListener(OnSoundButtonPressed);
        }
    }

    private void SetupSettingsButton()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject btnObj = GameObject.Find("SettingsButton");
        if (btnObj == null)
        {
            btnObj = new GameObject("SettingsButton");
            btnObj.transform.SetParent(canvas.transform, false);
            
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(1, 1, 1, 0); // Transparan arka plan - sadece icon göster
            btnImg.raycastTarget = true; // Button kendisi raycast almalı
            
            // LayoutElement ekle - boyutu kesin set et, Layout Group'ları bypass et
            LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = settingsButtonSize;
            layoutElement.preferredHeight = settingsButtonSize;
            
            settingsButton = btnObj.AddComponent<Button>();
            
            RectTransform rt = btnObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1, 1); rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 1); rt.anchoredPosition = new Vector2(-50, -50);
            rt.sizeDelta = new Vector2(settingsButtonSize, settingsButtonSize); // Button boyutu

            // Icon Child
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(btnObj.transform, false);
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = settingsIconSprite;
            iconImg.color = (settingsIconSprite != null) ? Color.white : new Color(1, 1, 1, 0.8f);
            iconImg.raycastTarget = true; // Icon da tıklanabilir
            
            RectTransform iconRt = iconObj.GetComponent<RectTransform>();
            iconRt.anchorMin = Vector2.zero;
            iconRt.anchorMax = Vector2.one;
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero; // Icon parent button'u tamamen doldursun
        }
        else
        {
            settingsButton = btnObj.GetComponent<Button>();
            
            // Varsa zaten - LayoutElement ekle/kontrol et
            LayoutElement layoutElement = btnObj.GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = btnObj.AddComponent<LayoutElement>();
            }
            layoutElement.preferredWidth = settingsButtonSize;
            layoutElement.preferredHeight = settingsButtonSize;
            
            // RectTransform boyutlarını da set et
            RectTransform rt = btnObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(settingsButtonSize, settingsButtonSize);
            }
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(OpenSettings);
            settingsButton.onClick.AddListener(OpenSettings);
            
            // Icon'ün boyutunu da ayarla
            Transform iconTrans = settingsButton.transform.Find("Icon");
            if (iconTrans != null)
            {
                RectTransform iconRt = iconTrans.GetComponent<RectTransform>();
                if (iconRt != null)
                {
                    iconRt.anchorMin = Vector2.zero;
                    iconRt.anchorMax = Vector2.one;
                    iconRt.offsetMin = Vector2.zero;
                    iconRt.offsetMax = Vector2.zero;
                }
            }
        }
    }

    private void OpenSettings()
    {
        SettingsUIManager settings = FindFirstObjectByType<SettingsUIManager>();
        if (settings != null) settings.ShowSettings();
    }

    private void SetupLayoutContainer()
    {
        Debug.Log("Layout Container kurulumu başladı...");

        // Try to find the best parent (Canvas or buttons' current parent)
        Transform parentTransform = null;
        if (classicButton != null) parentTransform = classicButton.transform.parent;
        
        if (parentTransform == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null) parentTransform = canvas.transform;
            Debug.Log(canvas != null ? "Canvas bulundu: " + canvas.name : "Canvas BULUNAMADI!");
        }
        
        if (parentTransform == null) parentTransform = transform;
        Debug.Log("Parent Transform: " + parentTransform.name);

        // Max width 448px container
        GameObject containerObj = new GameObject("ButtonContainer");
        containerObj.layer = 5; 
        containerObj.transform.SetParent(parentTransform, false);
        containerObj.transform.localScale = Vector3.one;
        containerObj.transform.SetAsLastSibling(); // Ensure it's in front of backgrounds
        
        RectTransform rt = containerObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(448, 600);
        
        if (classicButton != null) { 
            classicButton.transform.SetParent(rt, false); 
            classicButton.transform.localScale = Vector3.one; 
            classicButton.gameObject.SetActive(true);
        }

        if (balanceButton != null) { 
            balanceButton.transform.SetParent(rt, false); 
            balanceButton.transform.localScale = Vector3.one; 
            balanceButton.gameObject.SetActive(true);
        }

        if (soundButton != null) { 
            soundButton.transform.SetParent(rt, false); 
            soundButton.transform.localScale = Vector3.one; 
            soundButton.gameObject.SetActive(true);
        }

        // Vertical Layout Group (Space-y-5)
        VerticalLayoutGroup vlg = containerObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 20; 
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlHeight = true; 
        vlg.childControlWidth = true;
        vlg.childForceExpandHeight = false; 
        vlg.childForceExpandWidth = false;
        vlg.padding = new RectOffset(0, 0, 32, 0);

        Debug.Log("Layout Container başarıyla oluşturuldu.");
    }

    private void SetupPremiumClassicButton()
    {
        if (classicButton == null) return;
        GameObject btnObj = classicButton.gameObject;
        
        // Ensure Effect Script is present
        if (btnObj.GetComponent<ClassicButtonEffects>() == null)
            btnObj.AddComponent<ClassicButtonEffects>();

        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        
        // ... (rest of the safe recovery logic)
        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        
        btnImg.enabled = true;
        btnImg.material = null; 
        if (roundedSprite != null) { btnImg.sprite = roundedSprite; btnImg.type = Image.Type.Sliced; }

        UIGradient grad = btnObj.GetComponent<UIGradient>();
        if (grad != null) Destroy(grad);

        classicButton.transition = Button.Transition.None;
        classicButton.targetGraphic = btnImg;

        TextMeshProUGUI txt = btnObj.GetComponentInChildren<TextMeshProUGUI>(true);
        if (txt != null)
        {
            txt.gameObject.SetActive(true);
            txt.color = Color.white;
            txt.text = "CLASSIC";
            txt.alignment = TextAlignmentOptions.Center;
            txt.fontSize = 40;
            txt.fontWeight = FontWeight.Bold;
        }

        foreach (Transform child in btnRt) {
            if (txt != null && child == txt.transform) continue;
            if (child.name.ToLower().Contains("text")) continue;
            Destroy(child.gameObject);
        }

        LayoutElement le = btnObj.GetComponent<LayoutElement>();
        if (le == null) le = btnObj.AddComponent<LayoutElement>();
        le.preferredHeight = 120;
        le.preferredWidth = 448;

        Debug.Log("[HOVER] Classic Button Mavi & Hover Aktif.");
    }



    private void SetupPremiumBalanceButton()
    {
        if (balanceButton == null) return;
        GameObject btnObj = balanceButton.gameObject;
        
        if (btnObj.GetComponent<ClassicButtonEffects>() == null)
            btnObj.AddComponent<ClassicButtonEffects>();

        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        
        btnImg.enabled = true;
        btnImg.color = new Color(0.2f, 0.8f, 0.2f, 1f); // Green for balance
        if (roundedSprite != null) { btnImg.sprite = roundedSprite; btnImg.type = Image.Type.Sliced; }

        balanceButton.transition = Button.Transition.None;
        balanceButton.targetGraphic = btnImg;

        TextMeshProUGUI txt = btnObj.GetComponentInChildren<TextMeshProUGUI>(true);
        if (txt != null)
        {
            txt.gameObject.SetActive(true);
            txt.color = Color.white;
            txt.text = "BALANCE";
            txt.alignment = TextAlignmentOptions.Center;
            txt.fontSize = 40;
            txt.fontWeight = FontWeight.Bold;
        }

        LayoutElement le = btnObj.GetComponent<LayoutElement>();
        if (le == null) le = btnObj.AddComponent<LayoutElement>();
        le.preferredHeight = 120;
        le.preferredWidth = 448;
    }

    public void OnBalanceButtonPressed()
    {
        Debug.Log("Balance Mode başlatılıyor...");
        SceneManager.LoadScene(balanceSceneName);
    }

    private void SetupPremiumSoundButton()
    {
        if (soundButton == null) return;
        GameObject btnObj = soundButton.gameObject;
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        
        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        btnImg.enabled = true;
        btnImg.material = null;
        btnImg.color = new Color(1, 1, 1, 0.6f);
        if (roundedSprite != null) { btnImg.sprite = roundedSprite; btnImg.type = Image.Type.Sliced; }
        
        foreach (Transform child in btnRt) {
            if (!child.name.ToLower().Contains("icon")) Destroy(child.gameObject);
        }
        
        PremiumUIUtils.CreateIcon(btnRt, "🔊", 28, Color.black);
        soundButton.transition = Button.Transition.None;
        soundButton.targetGraphic = btnImg;
    }

    private void OnSoundButtonPressed()
    {
        AudioManager audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.ToggleMute();
            bool isMuted = audioManager.IsMuted();
            soundButton.gameObject.GetComponent<SoundButtonEffects>().SetSoundState(!isMuted);
        }
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null) field.SetValue(target, value);
    }

    public void OnClassicButtonPressed()
    {
        Debug.Log("Classic Mode başlatılıyor...");
        SceneManager.LoadScene(gameplaySceneName);
    }



    private void OnDestroy()
    {
        if (classicButton != null) classicButton.onClick.RemoveListener(OnClassicButtonPressed);
        if (soundButton != null) soundButton.onClick.RemoveListener(OnSoundButtonPressed);
    }
}
