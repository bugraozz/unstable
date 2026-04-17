using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// Gameplay sahnesine RuntimeSceneSetup prefab'ı oluşturan ve ekleyen editor script.
/// Tools > Block Blast > Create Gameplay Setup Prefab menüsünden çalıştırın.
/// </summary>
public class GameplaySetupEditor : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Block Blast/Create Gameplay Setup Prefab")]
    public static void CreateGameplaySetupPrefab()
    {
        // RuntimeSceneSetup prefab'ı oluştur
        string prefabPath = "Assets/BlockBlastFeatures/Prefabs/RuntimeSceneSetup.prefab";
        
        if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Prefabs"))
            System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Prefabs");

        GameObject setupObj = new GameObject("RuntimeSceneSetup");
        RuntimeSceneSetup setup = setupObj.AddComponent<RuntimeSceneSetup>();

        // Referansları ata
        SerializedObject so = new SerializedObject(setup);
        
        // Shape Prefab - ara ve ata
        GameObject shapePrefab = FindOrCreateShapePrefab();
        so.FindProperty("shapePrefab").objectReferenceValue = shapePrefab?.GetComponent<Shape>();

        // CellBackground Prefab
        GameObject cellBg = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlockBlastFeatures/Prefabs/CellBackground.prefab");
        so.FindProperty("cellBackgroundPrefab").objectReferenceValue = cellBg;

        // ScriptableObjects
        BlockLifecycleManager blm = FindAsset<BlockLifecycleManager>("t:BlockLifecycleManager");
        so.FindProperty("lifecycleManager").objectReferenceValue = blm;

        BlockTypeListVariable randomBlocks = FindAsset<BlockTypeListVariable>("t:BlockTypeListVariable RandomBlocks");
        so.FindProperty("randomBlocks").objectReferenceValue = randomBlocks;

        Grid mainGrid = FindAsset<Grid>("t:Grid MainGrid");
        so.FindProperty("mainGrid").objectReferenceValue = mainGrid;

        IntegerVariable scoreVar = FindAsset<IntegerVariable>("t:IntegerVariable ScoreVariable");
        so.FindProperty("scoreVariable").objectReferenceValue = scoreVar;

        BooleanVariable inputEnabled = FindAsset<BooleanVariable>("t:BooleanVariable IsInputEnabled");
        so.FindProperty("isInputEnabled").objectReferenceValue = inputEnabled;

        IntegerVariable highscoreVar = FindAsset<IntegerVariable>("t:IntegerVariable HighscoreVariable");
        so.FindProperty("highscoreVariable").objectReferenceValue = highscoreVar;

        // Combo Text Prefab
        GameObject comboPrefab = FindOrCreateComboTextPrefab();
        so.FindProperty("comboTextPrefab").objectReferenceValue = comboPrefab;

        // ShapeDatas
        string[] shapeGuids = AssetDatabase.FindAssets("t:ShapeData");
        SerializedProperty shapeDatasArray = so.FindProperty("shapeDatas");
        shapeDatasArray.arraySize = shapeGuids.Length;
        for (int i = 0; i < shapeGuids.Length; i++)
        {
            ShapeData sd = AssetDatabase.LoadAssetAtPath<ShapeData>(AssetDatabase.GUIDToAssetPath(shapeGuids[i]));
            shapeDatasArray.GetArrayElementAtIndex(i).objectReferenceValue = sd;
        }

        // Font
        TMP_FontAsset font = FindAsset<TMP_FontAsset>("t:TMP_FontAsset LiberationSans");
        so.FindProperty("defaultFont").objectReferenceValue = font;

        so.ApplyModifiedProperties();

        // Prefab olarak kaydet
        PrefabUtility.SaveAsPrefabAsset(setupObj, prefabPath);
        DestroyImmediate(setupObj);

        Debug.Log($"RuntimeSceneSetup prefab oluşturuldu: {prefabPath}");
        Debug.Log("Bu prefab'ı SampleScene'e sürükleyin veya 'Add to Current Scene' butonunu kullanın.");
    }

    [MenuItem("Tools/Block Blast/Add RuntimeSetup to Current Scene")]
    public static void AddRuntimeSetupToCurrentScene()
    {
        // Mevcut sahnede RuntimeSceneSetup var mı kontrol et
        RuntimeSceneSetup existing = FindObjectOfType<RuntimeSceneSetup>();
        if (existing != null)
        {
            Debug.LogWarning("RuntimeSceneSetup zaten sahnede mevcut!");
            Selection.activeGameObject = existing.gameObject;
            return;
        }

        // Prefab'ı yükle
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlockBlastFeatures/Prefabs/RuntimeSceneSetup.prefab");
        if (prefab == null)
        {
            Debug.LogError("RuntimeSceneSetup prefab bulunamadı! Önce 'Create Gameplay Setup Prefab' çalıştırın.");
            return;
        }

        // Sahneye ekle
        GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        Undo.RegisterCreatedObjectUndo(instance, "Add RuntimeSceneSetup");
        
        Selection.activeGameObject = instance;
        Debug.Log("RuntimeSceneSetup sahneye eklendi!");
    }

    private static GameObject FindOrCreateShapePrefab()
    {
        // Önce mevcut prefab'ı ara
        GameObject shapePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlockBlastFeatures/Prefabs/Shape.prefab");
        if (shapePrefab != null) return shapePrefab;

        // ShapeContainer'ı dene
        shapePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ShapeContainer.prefab");
        if (shapePrefab != null) return shapePrefab;

        // Arama yap
        string[] guids = AssetDatabase.FindAssets("t:Prefab Shape");
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go != null && go.GetComponent<Shape>() != null)
                return go;
        }

        // Bulunamadıysa oluştur
        Debug.LogWarning("Shape prefab bulunamadı, yeni oluşturuluyor...");
        GameObject tempShape = new GameObject("Shape");
        tempShape.AddComponent<Shape>();

        string prefabPath = "Assets/BlockBlastFeatures/Prefabs/Shape.prefab";
        shapePrefab = PrefabUtility.SaveAsPrefabAsset(tempShape, prefabPath);
        DestroyImmediate(tempShape);

        return shapePrefab;
    }

    private static GameObject FindOrCreateComboTextPrefab()
    {
        string prefabPath = "Assets/BlockBlastFeatures/Prefabs/ComboText.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab != null) return prefab;

        Debug.LogWarning("ComboText prefab bulunamadı, oluşturuluyor...");
        GameObject go = new GameObject("ComboText");
        
        // UI Text
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(go.transform);
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "COMBO!";
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 2; // World space scale approximation or adjusted in code
        
        go.AddComponent<FloatingEffect>();

        prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        DestroyImmediate(go);
        return prefab;
    }

    private static T FindAsset<T>(string filter) where T : Object
    {
        string[] guids = AssetDatabase.FindAssets(filter);
        if (guids.Length > 0)
        {
            return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        return null;
    }
#endif
}
