using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using TMPro;

/// <summary>
/// Runtime scene kurulumu. Editor-only SceneSetup mantığını runtime'da çalıştırır.
/// Oyun sahnesine bu component'i ekleyin ve Inspector'dan gerekli referansları atayın.
/// </summary>
public class RuntimeSceneSetup : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Shape shapePrefab;
    [SerializeField] private GameObject cellBackgroundPrefab;

    [Header("ScriptableObjects")]
    [SerializeField] private BlockLifecycleManager lifecycleManager;
    [SerializeField] private BlockTypeListVariable randomBlocks;
    [SerializeField] private Grid mainGrid;
    [SerializeField] private IntegerVariable scoreVariable;
    [SerializeField] private IntegerVariable highscoreVariable;
    [SerializeField] private BooleanVariable isInputEnabled;
    [SerializeField] private List<ShapeData> shapeDatas;
    [SerializeField] private GameObject comboTextPrefab;

    [Header("UI References")]
    [SerializeField] private TMP_FontAsset defaultFont;
    [SerializeField] private Sprite settingsButtonSprite;
    [SerializeField] private Sprite settingsIconSprite;

    [Header("Settings")]
    [SerializeField] private bool setupOnAwake = true;
    [SerializeField] private bool debugMode = true;
    [SerializeField] private bool isBalanceMode = false;
    [SerializeField] private float settingsButtonSize = 135f;
    [SerializeField] private float settingsIconSize = 100f;
    [SerializeField] private Sprite roundedSpriteReference; 

    [Header("Visual Polish")]
    [SerializeField] private UnityEngine.Rendering.VolumeProfile volumeProfile;
    [SerializeField] private Material blockMaterial;
    
    // Internal members
    private ShapeSpawner shapeSpawner;
    private GridManager gridManager;
    private UnityEngine.Rendering.Volume globalVolume;
    private Material runtimeBlockMaterial;
    private InGameUIManager uiManager;
    private HighscoreManager highscoreManager;

    private void Awake()
    {
        if (setupOnAwake)
        {
            SetupScene();
        }
    }

    public void SetupScene()
    {
        // Önce referansları kontrol et
        if (!ValidateReferences())
        {
            Debug.LogError("RuntimeSceneSetup: Eksik referanslar var! Inspector'dan atamaları kontrol edin.");
            return;
        }

        if (!isBalanceMode)
        {
            SetupGridManager();
        }
        else
        {
            if (debugMode) Debug.Log("RuntimeSceneSetup: Running in Balance Mode (No GridManager).");
            gridManager = null; // Explicitly null
        }
        SetupShapeSpawner();
        SetupOtherManagers();
        SetupCamera();
        SetupBackground();
        SetupPostProcessing();
        SetupBlockMaterial();
        SetupUI();
        
        // GridManager ve ShapeSpawner'ı bekle, sonra başlat
        StartCoroutine(DelayedStart());
    }

    private System.Collections.IEnumerator DelayedStart()
    {
        // Bir frame bekle ki tüm component'ler hazır olsun
        yield return null;
        
        // GridManager'ı manuel başlat (çünkü Start() metodunda çalışıyor)
        if (gridManager != null)
        {
            // Grid zaten Start'ta initialize ediliyor, sadece kontrol et
            if (debugMode) Debug.Log("GridManager hazır.");
        }

        // Shapes spawn etmeyi zorla
        yield return null;
        
        if (shapeSpawner != null)
        {
            // ShapeSpawner.Start() zaten SpawnShapes çağırıyor
            // Ama referanslar doğru atanmışsa çalışması lazım
            if (debugMode) Debug.Log("ShapeSpawner hazır. Shapes spawn edilmeli.");
        }
        
        Debug.Log("Runtime Scene Setup tamamlandı!");
    }

    private bool ValidateReferences()
    {
        bool valid = true;
        
        if (shapePrefab == null) { Debug.LogError("shapePrefab eksik!"); valid = false; }
        if (randomBlocks == null) { Debug.LogError("randomBlocks eksik!"); valid = false; }
        if (mainGrid == null) { Debug.LogError("mainGrid eksik!"); valid = false; }
        if (shapeDatas == null || shapeDatas.Count == 0) { Debug.LogError("shapeDatas eksik!"); valid = false; }
        if (lifecycleManager == null) { Debug.LogError("lifecycleManager eksik!"); valid = false; }
        
        return valid;
    }

    private void SetupGridManager()
    {
        GameObject gridObj = GameObject.Find("GridManager");
        if (gridObj == null)
        {
            gridObj = new GameObject("GridManager");
        }
        gridManager = gridObj.GetComponent<GridManager>();
        if (gridManager == null) gridManager = gridObj.AddComponent<GridManager>();
        
        SetPrivateField(gridManager, "grid", mainGrid);
        SetPrivateField(gridManager, "_randomBlocks", randomBlocks);
        SetPrivateField(gridManager, "scoreVariable", scoreVariable);
        SetPrivateField(gridManager, "cellBackgroundPrefab", cellBackgroundPrefab);
        SetPrivateField(gridManager, "uiManager", uiManager);
        SetPrivateField(gridManager, "blockMaterial", blockMaterial);
        SetPrivateField(gridManager, "shapeDatas", shapeDatas);
        
        if (debugMode) Debug.Log("GridManager kuruldu.");
        
        gridManager.SpawnInitialBlocks(3);
    }

    private void SetupShapeSpawner()
    {
        if (shapeDatas == null || shapeDatas.Count < 10) // If empty or suspiciously small
        {
            // Note: Dynamic loading via AssetDatabase is editor-only and will fail in builds.
            // Better behavior: Log warning and proceed with what's assigned.
            Debug.LogWarning("RuntimeSceneSetup: shapeDatas listesi boş veya yetersiz. Lütfen Inspector'dan atayın.");
        }

        GameObject spawnerObj = GameObject.Find("ShapeSpawner");
        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("ShapeSpawner");
        }

        shapeSpawner = spawnerObj.GetComponent<ShapeSpawner>();
        if (shapeSpawner == null) shapeSpawner = spawnerObj.AddComponent<ShapeSpawner>();

        // Spawn Points oluştur
        Transform spawnLeft = spawnerObj.transform.Find("SpawnPoint_Left");
        if (spawnLeft == null)
        {
            GameObject p1 = new GameObject("SpawnPoint_Left");
            p1.transform.SetParent(spawnerObj.transform);
            spawnLeft = p1.transform;
        }
        spawnLeft.transform.position = new Vector3(-0.5f, -3.5f, 0); // Restore to tray area

        Transform spawnCenter = spawnerObj.transform.Find("SpawnPoint_Center");
        if (spawnCenter == null)
        {
            GameObject p2 = new GameObject("SpawnPoint_Center");
            p2.transform.SetParent(spawnerObj.transform);
            spawnCenter = p2.transform;
        }
        spawnCenter.transform.position = new Vector3(3.5f, -3.5f, 0); // Restore to tray area

        Transform spawnRight = spawnerObj.transform.Find("SpawnPoint_Right");
        if (spawnRight == null)
        {
            GameObject p3 = new GameObject("SpawnPoint_Right");
            p3.transform.SetParent(spawnerObj.transform);
            spawnRight = p3.transform;
        }
        spawnRight.transform.position = new Vector3(7.5f, -3.5f, 0); // Restore to tray area

        // Referansları ata
        SetPrivateField(shapeSpawner, "spawnPoints", new Transform[] { spawnLeft, spawnCenter, spawnRight });
        SetPrivateField(shapeSpawner, "shapePrefab", shapePrefab);
        SetPrivateField(shapeSpawner, "lifecycleManager", lifecycleManager);
        SetPrivateField(shapeSpawner, "blockTypes", randomBlocks);
        SetPrivateField(shapeSpawner, "shapeDatas", shapeDatas);
        
        if (debugMode) Debug.Log("ShapeSpawner kuruldu.");
    }

    private void SetupOtherManagers()
    {
        // DragManager
        GameObject dragObj = GameObject.Find("DragManager");
        if (dragObj == null)
        {
            dragObj = new GameObject("DragManager");
        }
        DragManager dragManager = dragObj.GetComponent<DragManager>();
        if (dragManager == null) dragManager = dragObj.AddComponent<DragManager>();
        
        SetPrivateField(dragManager, "gridManager", gridManager);
        
        BalanceSceneManager balManager = Object.FindFirstObjectByType<BalanceSceneManager>();
        SetPrivateField(dragManager, "balanceManager", balManager);

        SetPrivateField(dragManager, "shapeSpawner", shapeSpawner);

        // InputManager
        GameObject inputObj = GameObject.Find("InputManager");
        if (inputObj == null)
        {
            inputObj = new GameObject("InputManager");
        }
        InputManager inputMgr = inputObj.GetComponent<InputManager>();
        if (inputMgr == null) inputMgr = inputObj.AddComponent<InputManager>();
        SetPrivateField(inputMgr, "isInputEnabled", isInputEnabled);

        // AudioManager
        GameObject audioObj = GameObject.Find("AudioManager");
        if (audioObj == null)
        {
            audioObj = new GameObject("AudioManager");
        }
        if (audioObj.GetComponent<AudioManager>() == null) audioObj.AddComponent<AudioManager>();
        
        // HighscoreManager
        GameObject hsObj = GameObject.Find("HighscoreManager");
        if (hsObj == null) hsObj = new GameObject("HighscoreManager");
        highscoreManager = hsObj.GetComponent<HighscoreManager>();
        if (highscoreManager == null) highscoreManager = hsObj.AddComponent<HighscoreManager>();
        SetPrivateField(highscoreManager, "scoreVariable", scoreVariable);
        SetPrivateField(highscoreManager, "highscoreVariable", highscoreVariable);

        if (debugMode) Debug.Log("Diğer manager'lar kuruldu.");
    }

    private void SetupCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            if (isBalanceMode)
            {
                // Orthographic view matching Classic mode!
                mainCam.orthographic = true;
                mainCam.orthographicSize = 10f;
                mainCam.transform.position = new Vector3(3.5f, 3.5f, -10f);
                mainCam.transform.rotation = Quaternion.identity;
                mainCam.backgroundColor = new Color(0.15f, 0.15f, 0.2f); // Neutral dark blue for visibility
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                
                // Move Platform to a visible spot in the middle
                GameObject platform = GameObject.Find("Platform");
                if (platform != null)
                {
                    platform.transform.position = new Vector3(3.5f, 4.0f, 0f);
                    
                    // CRITICAL: Disable any extra cameras on the platform that might be overriding the view!
                    Camera[] extraCams = platform.GetComponentsInChildren<Camera>();
                    foreach(var cam in extraCams) {
                        if (cam != mainCam) cam.enabled = false;
                    }
                }
            }
            else
            {
                // Classic 2D "Block Blast" görünümü için Orthographic kamera
                mainCam.transform.position = new Vector3(3.5f, 3.5f, -10f); // Center of 8x8 grid
                mainCam.transform.rotation = Quaternion.identity;
                
                mainCam.orthographic = true;
                mainCam.orthographicSize = 10f; // Genişlik için ayarlanmış sabit değer
            }
        }
    }

    private void SetupBackground()
    {
        GameObject bgObj = GameObject.Find("WorldBackground");
        if (bgObj == null)
        {
            bgObj = new GameObject("WorldBackground");
            SpriteRenderer worldSr = bgObj.AddComponent<SpriteRenderer>();
            worldSr.sortingOrder = -100;
            // Center background on camera
            bgObj.transform.position = new Vector3(3.5f, 3.5f, 20f);
            bgObj.transform.localScale = new Vector3(50f, 80f, 1f);
            
            Sprite bgSprite = Resources.Load<Sprite>("GameplayBackground");
            if (bgSprite != null) worldSr.sprite = bgSprite;
            else {
                // Procedural color if sprite missing
                Texture2D tex = new Texture2D(1,1);
                tex.SetPixel(0,0, Color.white); tex.Apply();
                worldSr.sprite = Sprite.Create(tex, new Rect(0,0,1,1), Vector2.one*0.5f);
                worldSr.color = new Color(0.1f, 0.1f, 0.15f);
            }
        }
    }

    private void SetupPostProcessing()
    {
        GameObject volumeObj = GameObject.Find("GlobalVolume");
        if (volumeObj == null) volumeObj = new GameObject("GlobalVolume");
        
        globalVolume = volumeObj.GetComponent<UnityEngine.Rendering.Volume>();
        if (globalVolume == null) globalVolume = volumeObj.AddComponent<UnityEngine.Rendering.Volume>();
        
        globalVolume.isGlobal = true;
        
        globalVolume.profile = volumeProfile;
        
        // Set values for Bloom/Vignette if profile exists
        if (globalVolume.profile != null)
        {
            if (globalVolume.profile.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var bloom))
            {
                bloom.intensity.Override(1.5f);
                bloom.threshold.Override(0.8f);
            }
            if (globalVolume.profile.TryGet<UnityEngine.Rendering.Universal.Vignette>(out var vignette))
            {
                vignette.intensity.Override(0.35f);
                vignette.smoothness.Override(0.4f);
            }
        }
    }

    private void SetupBlockMaterial()
    {
        if (blockMaterial != null)
        {
            runtimeBlockMaterial = new Material(blockMaterial);
        }
        else
        {
            // Fallback: Create a simple lit/unlit material that supports bloom
            Shader spriteShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (spriteShader == null) spriteShader = Shader.Find("Sprites/Default");
            
            runtimeBlockMaterial = new Material(spriteShader);
        }
        
        // Boost color for bloom if using HDR
        if (runtimeBlockMaterial != null)
        {
            runtimeBlockMaterial.EnableKeyword("_EMISSION");
        }
        
        // Pass to spawner
        if (shapeSpawner != null)
        {
            SetPrivateField(shapeSpawner, "gridManager", gridManager);
            SetPrivateField(shapeSpawner, "blockMaterial", runtimeBlockMaterial);
        }
    }

    private void SetupUI()
    {
        // 1. Find or Create the Manager
        uiManager = Object.FindFirstObjectByType<InGameUIManager>(FindObjectsInactive.Include);
        if (uiManager == null)
        {
            GameObject managerObj = new GameObject("InGameUIManager");
            uiManager = managerObj.AddComponent<InGameUIManager>();
        }

        // 2. Ensure Canvas Exists and is Top-Most
        GameObject uiCanvas = GameObject.Find("CanvasUI");
        if (uiCanvas == null)
        {
            Canvas c = Object.FindFirstObjectByType<Canvas>();
            if (c != null && c.name != "Canvas") uiCanvas = c.gameObject;
            else
            {
                uiCanvas = new GameObject("CanvasUI");
                Canvas canvas = uiCanvas.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 999;
                CanvasScaler cs = uiCanvas.AddComponent<CanvasScaler>();
                cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                cs.referenceResolution = new Vector2(1080, 1920);
                uiCanvas.AddComponent<GraphicRaycaster>();
            }
        }

        // 3. Ensure EventSystem exists
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        // 4. RESTORE Score display
        Transform scoreTrans = uiCanvas.transform.Find("ScoreText");
        if (scoreTrans == null)
        {
            GameObject txtObj = new GameObject("ScoreText");
            txtObj.transform.SetParent(uiCanvas.transform, false);
            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            if (defaultFont != null) tmp.font = defaultFont;
            tmp.text = "0"; tmp.fontSize = 140; tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white; tmp.fontStyle = FontStyles.Bold;
            RectTransform rt = txtObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0, -100);
            rt.sizeDelta = new Vector2(600, 200);
            scoreTrans = txtObj.transform;
        }
        
        ScoreDisplay sdScore = scoreTrans.GetComponent<ScoreDisplay>() ?? scoreTrans.gameObject.AddComponent<ScoreDisplay>();
        SetPrivateField(sdScore, "scoreText", scoreTrans.GetComponent<TextMeshProUGUI>());
        SetPrivateField(sdScore, "scoreVariable", scoreVariable);

        // 5. RESTORE Highscore display
        Transform hsTrans = uiCanvas.transform.Find("HighscoreText");
        if (hsTrans == null)
        {
            GameObject txtObj = new GameObject("HighscoreText");
            txtObj.transform.SetParent(uiCanvas.transform, false);
            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            if (defaultFont != null) tmp.font = defaultFont;
            tmp.text = "BEST: 0"; tmp.fontSize = 50; tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.color = new Color(1f, 0.85f, 0.2f); // Gold
            tmp.fontStyle = FontStyles.Bold;
            RectTransform rt = txtObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1); rt.anchoredPosition = new Vector2(50, -50);
            rt.sizeDelta = new Vector2(400, 100);
            hsTrans = txtObj.transform;
        }

        ScoreDisplay sdHs = hsTrans.GetComponent<ScoreDisplay>() ?? hsTrans.gameObject.AddComponent<ScoreDisplay>();
        SetPrivateField(sdHs, "scoreText", hsTrans.GetComponent<TextMeshProUGUI>());
        SetPrivateField(sdHs, "scoreVariable", highscoreVariable);

        // 6. DEFINITIVE SETTINGS BUTTON CREATION
        Button settingsBtn = GetPrivateField<Button>(uiManager, "settingsButton");
        GameObject btnObj = GameObject.Find("SettingsButton");
        
        if (settingsBtn == null && btnObj != null) settingsBtn = btnObj.GetComponent<Button>();

        if (settingsBtn == null)
        {
            btnObj = new GameObject("SettingsButton");
            btnObj.transform.SetParent(uiCanvas.transform, false);
            
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = (settingsButtonSprite != null) ? Color.white : new Color(0.85f, 0.2f, 0.2f, 1f); 
            if (settingsButtonSprite != null) btnImg.sprite = settingsButtonSprite;
            else if (roundedSpriteReference != null) { btnImg.sprite = roundedSpriteReference; btnImg.type = Image.Type.Sliced; }
            
            settingsBtn = btnObj.AddComponent<Button>();
            
            RectTransform rt = btnObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1, 1); rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 1); rt.anchoredPosition = new Vector2(-50, -50);
            rt.sizeDelta = new Vector2(settingsButtonSize, settingsButtonSize);

            // Icon Child
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(btnObj.transform, false);
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = settingsIconSprite;
            iconImg.color = (settingsIconSprite != null) ? Color.white : new Color(1, 1, 1, 0.6f);
            iconImg.raycastTarget = false;
            
            RectTransform iconRt = iconObj.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f); iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.sizeDelta = new Vector2(settingsIconSize, settingsIconSize);
            iconRt.anchoredPosition = Vector2.zero;
        }

        // 7. Link and Finalize
        SetPrivateField(uiManager, "settingsButton", settingsBtn);
        SetPrivateField(uiManager, "comboTextPrefab", comboTextPrefab);
        SetPrivateField(uiManager, "audioManager", Object.FindAnyObjectByType<AudioManager>());
        SetPrivateField(uiManager, "gridManager", gridManager);
        
        // Setup Ad Manager
        GameObject adObj = new GameObject("AdManager");
        SimulatedAdManager sam = adObj.AddComponent<SimulatedAdManager>();
        SetPrivateField(uiManager, "adManager", sam);

        SetPrivateField(uiManager, "scoreVariable", scoreVariable);
        SetPrivateField(uiManager, "highscoreVariable", highscoreVariable);
        
        // 8. Setup Game Over Panel if missing
        GameObject gameOverGo = GetPrivateField<GameObject>(uiManager, "gameOverPanel");
        if (gameOverGo == null)
        {
            // Try to find by name in the canvas
            Transform goTrans = uiCanvas.transform.Find("GameOverPanel");
            if (goTrans != null) 
            {
                gameOverGo = goTrans.gameObject;
                SetPrivateField(uiManager, "gameOverPanel", gameOverGo);
            }
            else
            {
                // Create a basic one for now or Log
                Debug.LogWarning("[RuntimeSceneSetup] GameOverPanel not found in CanvasUI. Please add one to the prefab/scene.");
            }
        }

        // APPLY STYLES (This is the critical fix for MainMenu loading)
        uiManager.ApplySettingsButtonStyle();
        uiManager.SetupListeners();
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        if (target == null) return;
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null) field.SetValue(target, value);
    }

    private T GetPrivateField<T>(object target, string fieldName)
    {
        if (target == null) return default;
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            object value = field.GetValue(target);
            if (value is T typedValue) return typedValue;
        }
        return default;
    }
}

