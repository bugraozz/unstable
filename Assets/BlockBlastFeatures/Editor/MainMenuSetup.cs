using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// MainMenu sahnesi için UI kurulum scripti - UNSTABLE Tetris Blok Tasarım.
/// Her harf kendi tetris şeklinde, harfler bitişik, içlerinde yazı yok.
/// </summary>
public class MainMenuSetup : MonoBehaviour
{
#if UNITY_EDITOR
    // Blok Renkleri
    private static readonly Color ColorRed = new Color(0.95f, 0.3f, 0.3f, 1f);
    private static readonly Color ColorOrange = new Color(0.95f, 0.6f, 0.2f, 1f);
    private static readonly Color ColorYellow = new Color(0.95f, 0.85f, 0.2f, 1f);
    private static readonly Color ColorGreen = new Color(0.3f, 0.85f, 0.4f, 1f);
    private static readonly Color ColorCyan = new Color(0.3f, 0.85f, 0.85f, 1f);
    private static readonly Color ColorBlue = new Color(0.3f, 0.5f, 0.95f, 1f);
    private static readonly Color ColorPurple = new Color(0.6f, 0.3f, 0.9f, 1f);
    private static readonly Color ColorPink = new Color(0.95f, 0.4f, 0.7f, 1f);

    // UI Renkleri
    private static readonly Color WhiteButtonBg = new Color(0.98f, 0.98f, 1f, 1f);
    private static readonly Color RedButtonBg = new Color(0.9f, 0.25f, 0.2f, 1f);
    private static readonly Color BlueText = new Color(0.2f, 0.45f, 0.75f, 1f);

    // Blok boyutu
    private static float blockSize = 28f;
    private static float gap = 2f;

    [UnityEditor.MenuItem("Tools/Block Blast/Create MainMenu Scene")]
    public static void CreateMainMenuScene()
    {
        if (UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().isDirty)
        {
            if (!UnityEditor.EditorUtility.DisplayDialog("Kaydet?", 
                "Mevcut sahneyi kaydetmek istiyor musunuz?", "Evet", "Hayır"))
            {
                return;
            }
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        }

        CreateRoundedSprite();
        CreateBlockSprite();

        var newScene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects,
            UnityEditor.SceneManagement.NewSceneMode.Single);

        GameObject canvasObj = new GameObject("MainMenuCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasObj.AddComponent<GraphicRaycaster>();

        CreateBackground(canvasObj.transform);
        CreateTetrisLogo(canvasObj.transform);

        GameObject classicBtn = CreateMenuButton(canvasObj.transform, "ClassicButton", "Classic Tetris", 
            WhiteButtonBg, BlueText, new Vector2(0, 50), true);

        CreateDecorativeBlocks(canvasObj.transform);
        CreateBottomButtons(canvasObj.transform);

        GameObject managerObj = new GameObject("MainMenuManager");
        MainMenuManager manager = managerObj.AddComponent<MainMenuManager>();
        
        UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(manager);
        so.FindProperty("classicButton").objectReferenceValue = classicBtn.GetComponent<Button>();
        so.ApplyModifiedProperties();

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        string scenePath = "Assets/BlockBlastFeatures/Scenes/MainMenu.unity";
        if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Scenes"))
            System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Scenes");
            
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(newScene, scenePath);
        
        Debug.Log($"MainMenu scene oluşturuldu (Tetris Blok Logo - Bitişik): {scenePath}");
        
        AddSceneToBuildSettings(scenePath);
        AddSceneToBuildSettings("Assets/Scenes/SampleScene.unity");
    }

    private static void CreateRoundedSprite()
    {
        string spritePath = "Assets/BlockBlastFeatures/Art/UI/RoundedButton.png";
        if (System.IO.File.Exists(spritePath)) return;

        if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Art/UI"))
            System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Art/UI");

        int size = 64;
        int radius = 20;
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = 1f;
                int dx = 0, dy = 0;
                
                if (x < radius) dx = radius - x;
                else if (x >= size - radius) dx = x - (size - radius - 1);
                
                if (y < radius) dy = radius - y;
                else if (y >= size - radius) dy = y - (size - radius - 1);
                
                if (dx > 0 && dy > 0)
                {
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist > radius) alpha = 0f;
                    else if (dist > radius - 2) alpha = 1f - (dist - (radius - 2)) / 2f;
                }
                
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        
        tex.Apply();
        System.IO.File.WriteAllBytes(spritePath, tex.EncodeToPNG());
        UnityEditor.AssetDatabase.Refresh();
        
        UnityEditor.TextureImporter importer = UnityEditor.AssetImporter.GetAtPath(spritePath) as UnityEditor.TextureImporter;
        if (importer != null)
        {
            importer.textureType = UnityEditor.TextureImporterType.Sprite;
            importer.spriteImportMode = UnityEditor.SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(radius, radius, radius, radius);
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    private static void CreateBlockSprite()
    {
        string spritePath = "Assets/BlockBlastFeatures/Art/UI/BlockLetter.png";
        
        // Her zaman yeniden oluştur (daha iyi görünüm için)
        if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Art/UI"))
            System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Art/UI");

        int size = 32;
        int radius = 5;
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = 1f;
                int dx = 0, dy = 0;
                
                if (x < radius) dx = radius - x;
                else if (x >= size - radius) dx = x - (size - radius - 1);
                
                if (y < radius) dy = radius - y;
                else if (y >= size - radius) dy = y - (size - radius - 1);
                
                if (dx > 0 && dy > 0)
                {
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist > radius) alpha = 0f;
                }
                
                // 3D efekt - üst parlak, alt koyu
                float brightness = 1f;
                if (y > size * 0.7f) brightness = 0.75f;
                else if (y < size * 0.3f && alpha > 0) brightness = 1.25f;
                
                // Sol parlak, sağ koyu
                if (x < size * 0.2f && alpha > 0) brightness *= 1.1f;
                else if (x > size * 0.8f) brightness *= 0.9f;
                
                tex.SetPixel(x, y, new Color(brightness, brightness, brightness, alpha));
            }
        }
        
        tex.Apply();
        System.IO.File.WriteAllBytes(spritePath, tex.EncodeToPNG());
        UnityEditor.AssetDatabase.Refresh();
        
        UnityEditor.TextureImporter importer = UnityEditor.AssetImporter.GetAtPath(spritePath) as UnityEditor.TextureImporter;
        if (importer != null)
        {
            importer.textureType = UnityEditor.TextureImporterType.Sprite;
            importer.spriteImportMode = UnityEditor.SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    private static void CreateBackground(Transform parent)
    {
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(parent, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.53f, 0.81f, 0.98f, 1f);
        
        Sprite bgSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Art/UI/MenuBackground.png");
        if (bgSprite != null)
        {
            bgImage.sprite = bgSprite;
            bgImage.color = Color.white;
        }
        
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
    }

    private static void CreateTetrisLogo(Transform parent)
    {
        GameObject logoContainer = new GameObject("LogoContainer");
        logoContainer.transform.SetParent(parent, false);
        
        RectTransform containerRect = logoContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 0.72f);
        containerRect.anchorMax = new Vector2(0.5f, 0.72f);
        containerRect.pivot = new Vector2(0.5f, 0.5f);
        containerRect.anchoredPosition = Vector2.zero;
        containerRect.sizeDelta = new Vector2(900, 200);

        Sprite blockSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Art/UI/BlockLetter.png");

        float s = blockSize;
        float g = gap;
        
        // Harfler arası boşluk (bitişik ama hafif ayrık)
        float letterGap = 8f;
        
        // UNSTABLE - her harfin genişliğini hesapla ve bitişik yerleştir
        // U: 3 blok genişlik, N: 3 blok, S: 3 blok, T: 3 blok, A: 3 blok, B: 3 blok, L: 3 blok, E: 3 blok
        
        float totalWidth = 8 * (3 * (s + g)) + 7 * letterGap;
        float startX = -totalWidth / 2f;
        float currentX = startX;

        // U harfi
        CreateLetterU(logoContainer.transform, blockSprite, currentX, ColorRed);
        currentX += 3 * (s + g) + letterGap;

        // N harfi
        CreateLetterN(logoContainer.transform, blockSprite, currentX, ColorOrange);
        currentX += 3 * (s + g) + letterGap;

        // S harfi
        CreateLetterS(logoContainer.transform, blockSprite, currentX, ColorYellow);
        currentX += 3 * (s + g) + letterGap;

        // T harfi
        CreateLetterT(logoContainer.transform, blockSprite, currentX, ColorGreen);
        currentX += 3 * (s + g) + letterGap;

        // A harfi
        CreateLetterA(logoContainer.transform, blockSprite, currentX, ColorCyan);
        currentX += 3 * (s + g) + letterGap;

        // B harfi
        CreateLetterB(logoContainer.transform, blockSprite, currentX, ColorBlue);
        currentX += 3 * (s + g) + letterGap;

        // L harfi
        CreateLetterL(logoContainer.transform, blockSprite, currentX, ColorPurple);
        currentX += 3 * (s + g) + letterGap;

        // E harfi
        CreateLetterE(logoContainer.transform, blockSprite, currentX, ColorPink);
    }

    // Blok oluşturma - grid pozisyonuna göre
    private static void CreateBlock(Transform parent, Sprite sprite, float baseX, int gridX, int gridY, Color color)
    {
        float s = blockSize;
        float g = gap;
        
        GameObject block = new GameObject($"Block_{gridX}_{gridY}");
        block.transform.SetParent(parent, false);
        
        Image img = block.AddComponent<Image>();
        if (sprite != null) img.sprite = sprite;
        img.color = color;
        
        UnityEngine.UI.Shadow shadow = block.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.35f);
        shadow.effectDistance = new Vector2(2f, -2.5f);
        
        RectTransform rt = block.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        
        float x = baseX + gridX * (s + g);
        float y = gridY * (s + g) - (s + g); // Ortadaki gridY=1'i merkez almak için
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(s, s);
    }

    // U harfi - U şekli
    private static void CreateLetterU(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // U şekli:
        // #   #
        // #   #
        // # # #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 2, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 2, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
        CreateBlock(parent, sprite, baseX, 2, 0, color);
    }

    // N harfi
    private static void CreateLetterN(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // N şekli:
        // #   #
        // # # #
        // #   #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 2, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 2, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 2, 0, color);
    }

    // S harfi - S/Z tetromino
    private static void CreateLetterS(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // S şekli:
        //   # #
        //   #
        // # #
        CreateBlock(parent, sprite, baseX, 1, 2, color);
        CreateBlock(parent, sprite, baseX, 2, 2, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
    }

    // T harfi - T tetromino
    private static void CreateLetterT(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // T şekli:
        // # # #
        //   #
        //   #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 1, 2, color);
        CreateBlock(parent, sprite, baseX, 2, 2, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
    }

    // A harfi - Piramit
    private static void CreateLetterA(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // A şekli:
        //   #
        // # # #
        // #   #
        CreateBlock(parent, sprite, baseX, 1, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 2, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 2, 0, color);
    }

    // B harfi - Kare + dikey
    private static void CreateLetterB(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // B şekli (O tetromino + uzantı):
        // # #
        // # # #
        // # #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 1, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 2, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
    }

    // L harfi - L tetromino
    private static void CreateLetterL(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // L şekli:
        // #
        // #
        // # # #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
        CreateBlock(parent, sprite, baseX, 2, 0, color);
    }

    // E harfi
    private static void CreateLetterE(Transform parent, Sprite sprite, float baseX, Color color)
    {
        // E şekli:
        // # # #
        // # #
        // # # #
        CreateBlock(parent, sprite, baseX, 0, 2, color);
        CreateBlock(parent, sprite, baseX, 1, 2, color);
        CreateBlock(parent, sprite, baseX, 2, 2, color);
        CreateBlock(parent, sprite, baseX, 0, 1, color);
        CreateBlock(parent, sprite, baseX, 1, 1, color);
        CreateBlock(parent, sprite, baseX, 0, 0, color);
        CreateBlock(parent, sprite, baseX, 1, 0, color);
        CreateBlock(parent, sprite, baseX, 2, 0, color);
    }

    private static GameObject CreateMenuButton(Transform parent, string name, string text, 
        Color bgColor, Color textColor, Vector2 position, bool isWhiteStyle)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        
        Image btnImage = btnObj.AddComponent<Image>();
        
        Sprite roundedSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Art/UI/RoundedButton.png");
        if (roundedSprite != null)
        {
            btnImage.sprite = roundedSprite;
            btnImage.type = Image.Type.Sliced;
            btnImage.pixelsPerUnitMultiplier = 1.5f;
        }
        btnImage.color = bgColor;
        
        UnityEngine.UI.Shadow shadow = btnObj.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.25f);
        shadow.effectDistance = new Vector2(0, -4);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;
        
        ColorBlock colors = btn.colors;
        colors.normalColor = bgColor;
        colors.highlightedColor = isWhiteStyle ? 
            new Color(0.95f, 0.95f, 1f, 1f) : 
            new Color(bgColor.r * 1.1f, bgColor.g * 1.1f, bgColor.b * 1.1f, 1f);
        colors.pressedColor = isWhiteStyle ? 
            new Color(0.9f, 0.9f, 0.95f, 1f) : 
            new Color(bgColor.r * 0.85f, bgColor.g * 0.85f, bgColor.b * 0.85f, 1f);
        colors.fadeDuration = 0.1f;
        btn.colors = colors;

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.45f);
        btnRect.anchorMax = new Vector2(0.5f, 0.45f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = position;
        btnRect.sizeDelta = new Vector2(550, 100);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 42;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = textColor;
        tmp.fontStyle = FontStyles.Bold;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return btnObj;
    }

    private static void CreateDecorativeBlocks(Transform parent)
    {
        Sprite blockSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Art/UI/BlockLetter.png");
        
        // Sol alt - L şekli (mavi)
        CreateDecoBlock(parent, blockSprite, ColorBlue, new Vector2(-350, -650), 55, -12f);
        CreateDecoBlock(parent, blockSprite, ColorBlue, new Vector2(-295, -650), 55, -12f);
        CreateDecoBlock(parent, blockSprite, ColorBlue, new Vector2(-350, -595), 55, -12f);
        
        // Sağ alt - Kare (kırmızı)
        CreateDecoBlock(parent, blockSprite, ColorRed, new Vector2(310, -680), 55, 8f);
        CreateDecoBlock(parent, blockSprite, ColorRed, new Vector2(365, -680), 55, 8f);
        CreateDecoBlock(parent, blockSprite, ColorRed, new Vector2(310, -625), 55, 8f);
        CreateDecoBlock(parent, blockSprite, ColorRed, new Vector2(365, -625), 55, 8f);
    }

    private static void CreateDecoBlock(Transform parent, Sprite sprite, Color color, Vector2 pos, float size, float rotation)
    {
        GameObject block = new GameObject("DecoBlock");
        block.transform.SetParent(parent, false);
        
        Image img = block.AddComponent<Image>();
        if (sprite != null) img.sprite = sprite;
        img.color = color;
        
        UnityEngine.UI.Shadow shadow = block.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.3f);
        shadow.effectDistance = new Vector2(2, -3);
        
        RectTransform rt = block.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        rt.localRotation = Quaternion.Euler(0, 0, rotation);
    }

    private static void CreateBottomButtons(Transform parent)
    {
        Sprite roundedSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Art/UI/RoundedButton.png");
        
        CreateIconButton(parent, "InfoButton", "i", new Vector2(-80, -350), roundedSprite);
        CreateIconButton(parent, "SettingsButton", "⚙", new Vector2(80, -350), roundedSprite);
    }

    private static void CreateIconButton(Transform parent, string name, string icon, Vector2 pos, Sprite sprite)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        
        Image btnImage = btnObj.AddComponent<Image>();
        if (sprite != null)
        {
            btnImage.sprite = sprite;
            btnImage.type = Image.Type.Sliced;
        }
        btnImage.color = WhiteButtonBg;
        
        UnityEngine.UI.Shadow shadow = btnObj.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.2f);
        shadow.effectDistance = new Vector2(0, -3);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.45f);
        btnRect.anchorMax = new Vector2(0.5f, 0.45f);
        btnRect.anchoredPosition = pos;
        btnRect.sizeDelta = new Vector2(80, 80);

        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI tmp = iconObj.AddComponent<TextMeshProUGUI>();
        tmp.text = icon;
        tmp.fontSize = 36;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = BlueText;
        
        RectTransform iconRect = iconObj.GetComponent<RectTransform>();
        iconRect.anchorMin = Vector2.zero;
        iconRect.anchorMax = Vector2.one;
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;
    }

    private static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = new System.Collections.Generic.List<UnityEditor.EditorBuildSettingsScene>(
            UnityEditor.EditorBuildSettings.scenes);
        
        bool exists = false;
        foreach (var scene in scenes)
        {
            if (scene.path == scenePath)
            {
                exists = true;
                break;
            }
        }
        
        if (!exists)
        {
            scenes.Add(new UnityEditor.EditorBuildSettingsScene(scenePath, true));
            UnityEditor.EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"Build Settings'e eklendi: {scenePath}");
        }
    }
#endif
}
