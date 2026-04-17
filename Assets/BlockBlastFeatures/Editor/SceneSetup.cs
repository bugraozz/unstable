using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;

public class SceneSetup : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Block Blast/Setup Scene")]
    public static void Setup()
    {
        // 1. Setup Shape Spawner
        GameObject spawnerObj = GameObject.Find("ShapeSpawner");
        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("ShapeSpawner");
            Undo.RegisterCreatedObjectUndo(spawnerObj, "Create ShapeSpawner");
        }

        ShapeSpawner spawner = spawnerObj.GetComponent<ShapeSpawner>();
        if (spawner == null) spawner = Undo.AddComponent<ShapeSpawner>(spawnerObj);

        // Create Spawn Points
        if (spawnerObj.transform.Find("SpawnPoint_Left") == null)
        {
            GameObject p1 = new GameObject("SpawnPoint_Left");
            p1.transform.SetParent(spawnerObj.transform);
            p1.transform.position = new Vector3(0.5f, -3f, 0); // Approx valid pos
            Undo.RegisterCreatedObjectUndo(p1, "Create SpawnPoint");
        }
        if (spawnerObj.transform.Find("SpawnPoint_Center") == null)
        {
            GameObject p2 = new GameObject("SpawnPoint_Center");
            p2.transform.SetParent(spawnerObj.transform);
            p2.transform.position = new Vector3(3.5f, -3f, 0);
            Undo.RegisterCreatedObjectUndo(p2, "Create SpawnPoint");
        }
        if (spawnerObj.transform.Find("SpawnPoint_Right") == null)
        {
            GameObject p3 = new GameObject("SpawnPoint_Right");
            p3.transform.SetParent(spawnerObj.transform);
            p3.transform.position = new Vector3(6.5f, -3f, 0);
            Undo.RegisterCreatedObjectUndo(p3, "Create SpawnPoint");
        }

        // Try to assign Spawn Points to Script
        var points = new Transform[] {
            spawnerObj.transform.Find("SpawnPoint_Left"),
            spawnerObj.transform.Find("SpawnPoint_Center"),
            spawnerObj.transform.Find("SpawnPoint_Right")
        };
        
        // We use SerializedObject to safely modify fields for Undo support
        SerializedObject so = new SerializedObject(spawner);
        SerializedProperty prop = so.FindProperty("spawnPoints");
        if (prop != null)
        {
            prop.arraySize = 3;
            prop.GetArrayElementAtIndex(0).objectReferenceValue = points[0];
            prop.GetArrayElementAtIndex(1).objectReferenceValue = points[1];
            prop.GetArrayElementAtIndex(2).objectReferenceValue = points[2];
            so.ApplyModifiedProperties();
        }

        // Assign Dependencies for ShapeSpawner
        SerializedProperty spawnerShapePrfab = so.FindProperty("shapePrefab");
        if (spawnerShapePrfab != null && spawnerShapePrfab.objectReferenceValue == null)
        {
            GameObject shapePrefab = null;
            // 1. Try Loading from expected paths
            shapePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlockBlastFeatures/Prefabs/Shape.prefab");
            if(shapePrefab == null) shapePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Shape.prefab");

            // 2. Search if not found
            if (shapePrefab == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:GameObject Shape");
                foreach(string g in guids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(g);
                    if(p.Contains("Prefab") || p.EndsWith("Shape.prefab")) 
                    {
                        shapePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                        break;
                    }
                }
            }

            // 3. Create if still null
            if (shapePrefab == null)
            {
                GameObject tempShape = new GameObject("Shape");
                tempShape.AddComponent<Shape>(); 
                
                // Save to root for visibility/fallback
                string prefabPath = "Assets/BlockBlastFeatures/Prefabs/Shape.prefab";
                 if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Prefabs"))
                    System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Prefabs");

                shapePrefab = PrefabUtility.SaveAsPrefabAsset(tempShape, prefabPath);
                DestroyImmediate(tempShape);
                Debug.Log($"CREATED Shape Prefab at {prefabPath}");
            }
            
            if (shapePrefab != null)
            {
                spawnerShapePrfab.objectReferenceValue = shapePrefab;
                Debug.Log($"SUCCESS: Assigned Shape Prefab: {shapePrefab.name}");
            }
        }

        SerializedProperty spawnerLifecycle = so.FindProperty("lifecycleManager");
        if(spawnerLifecycle != null && spawnerLifecycle.objectReferenceValue == null)
        {
             BlockLifecycleManager blm = AssetDatabase.LoadAssetAtPath<BlockLifecycleManager>("Assets/BlockLifecycleManager.asset");
             if (blm == null)
             {
                 string[] guids = AssetDatabase.FindAssets("t:BlockLifecycleManager");
                 if(guids.Length > 0) blm = AssetDatabase.LoadAssetAtPath<BlockLifecycleManager>(AssetDatabase.GUIDToAssetPath(guids[0]));
             }
             if(blm != null) spawnerLifecycle.objectReferenceValue = blm;
        }

        SerializedProperty spawnerBlockTypes = so.FindProperty("blockTypes");
        // Force update if it's currently pointing to "DestroyedBlockTypes" which is wrong
        bool needsUpdate = (spawnerBlockTypes.objectReferenceValue == null);
        if (spawnerBlockTypes.objectReferenceValue != null && spawnerBlockTypes.objectReferenceValue.name.Contains("Destroyed")) needsUpdate = true;

        if(spawnerBlockTypes != null && needsUpdate)
        {
             BlockTypeListVariable btl = AssetDatabase.LoadAssetAtPath<BlockTypeListVariable>("Assets/RandomBlocks.asset"); // Root check first (user screenshot showed it there)
             if (btl == null) btl = AssetDatabase.LoadAssetAtPath<BlockTypeListVariable>("Assets/BlockBlastFeatures/ScriptableObjects/Variables/RandomBlocks.asset");
             
             if (btl == null)
             {
                 string[] guids = AssetDatabase.FindAssets("t:BlockTypeListVariable RandomBlocks");
                 foreach(string g in guids)
                 {
                     string p = AssetDatabase.GUIDToAssetPath(g);
                     if(p.Contains("Random"))
                     {
                         btl = AssetDatabase.LoadAssetAtPath<BlockTypeListVariable>(p);
                         break;
                     }
                 }
             }
             
             if (btl != null)
             {
                 spawnerBlockTypes.objectReferenceValue = btl;
                 Debug.Log($"SUCCESS: Assigned BlockTypes: {btl.name}");
             }
             else Debug.LogError("FAILURE: Could not find 'RandomBlocks' asset!");
        }

        SerializedProperty spawnerShapes = so.FindProperty("shapeDatas");
        if(spawnerShapes != null && spawnerShapes.arraySize == 0)
        {
            string[] guids = AssetDatabase.FindAssets("t:ShapeData");
            if(guids.Length > 0)
            {
                spawnerShapes.arraySize = guids.Length;
                for(int i=0; i<guids.Length; i++)
                {
                    spawnerShapes.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ShapeData>(AssetDatabase.GUIDToAssetPath(guids[i]));
                }
            }
        }

        so.ApplyModifiedProperties();

        // 2. Setup Drag Manager
        GameObject dragObj = GameObject.Find("DragManager");
        if (dragObj == null)
        {
            dragObj = new GameObject("DragManager");
            Undo.RegisterCreatedObjectUndo(dragObj, "Create DragManager");
        }
        if (dragObj.GetComponent<DragManager>() == null) Undo.AddComponent<DragManager>(dragObj);

        // 2b. Setup Input Manager
        GameObject inputObj = GameObject.Find("InputManager");
        if (inputObj == null)
        {
            inputObj = new GameObject("InputManager");
            Undo.RegisterCreatedObjectUndo(inputObj, "Create InputManager");
        }
        InputManager inputMgr = inputObj.GetComponent<InputManager>();
        if (inputMgr == null) inputMgr = Undo.AddComponent<InputManager>(inputObj);

        // Assign Dependencies for InputManager
        SerializedObject inputSO = new SerializedObject(inputMgr);
        SerializedProperty isInputProp = inputSO.FindProperty("isInputEnabled");
        if (isInputProp != null && isInputProp.objectReferenceValue == null)
        {
            // Search for the asset
            string[] guids = AssetDatabase.FindAssets("t:BooleanVariable IsInputEnabled");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                BooleanVariable boolVar = AssetDatabase.LoadAssetAtPath<BooleanVariable>(path);
                isInputProp.objectReferenceValue = boolVar;
                inputSO.ApplyModifiedProperties();
                Debug.Log($"Assigned IsInputEnabled to InputManager: {path}");
            }
            else
            {
                Debug.LogError("Could not find 'IsInputEnabled' BooleanVariable asset!");
            }
        }

        // 2c. Setup Audio Manager
        GameObject audioObj = GameObject.Find("AudioManager");
        if (audioObj == null)
        {
            audioObj = new GameObject("AudioManager");
            Undo.RegisterCreatedObjectUndo(audioObj, "Create AudioManager");
        }
        if (audioObj.GetComponent<AudioManager>() == null) Undo.AddComponent<AudioManager>(audioObj);

        // 2d. Setup Grid Manager
        GameObject gridObj = GameObject.Find("GridManager");
        if (gridObj == null)
        {
            gridObj = new GameObject("GridManager");
            Undo.RegisterCreatedObjectUndo(gridObj, "Create GridManager");
        }
        GridManager gridManager = gridObj.GetComponent<GridManager>();
        if (gridManager == null) gridManager = Undo.AddComponent<GridManager>(gridObj);

        // Assign GridManager Dependencies
        SerializedObject gridSO = new SerializedObject(gridManager);
        
        // 1. Assign MainGrid
        SerializedProperty gridProp = gridSO.FindProperty("grid");
        if (gridProp != null && gridProp.objectReferenceValue == null)
        {
            // Try specific path first
            string specificPath = "Assets/BlockBlastFeatures/ScriptableObjects/Components/Grid/MainGrid.asset";
            global::Grid gridAsset = AssetDatabase.LoadAssetAtPath<global::Grid>(specificPath);
            
            // If not found, try root or search
            if (gridAsset == null) gridAsset = AssetDatabase.LoadAssetAtPath<global::Grid>("Assets/MainGrid.asset");
            
            if (gridAsset == null)
            {
                 string[] guids = AssetDatabase.FindAssets("t:Grid MainGrid");
                 if (guids.Length > 0)
                    gridAsset = AssetDatabase.LoadAssetAtPath<global::Grid>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }

            if (gridAsset != null) 
            {
                gridProp.objectReferenceValue = gridAsset;
                Debug.Log($"SUCCESS: Assigned 'MainGrid' from {AssetDatabase.GetAssetPath(gridAsset)}");
            }
            else 
            {
                Debug.LogError("FAILURE: Could not find 'MainGrid' asset anywhere! Please verify it exists in the project.");
            }
        }

        // 2. Assign RandomBlocks
        SerializedProperty randomBlocksProp = gridSO.FindProperty("_randomBlocks");
        if (randomBlocksProp != null && randomBlocksProp.objectReferenceValue == null)
        {
            BlockTypeListVariable rbAsset = AssetDatabase.LoadAssetAtPath<BlockTypeListVariable>("Assets/BlockBlastFeatures/ScriptableObjects/Variables/RandomBlocks.asset");
            if (rbAsset == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:BlockTypeListVariable RandomBlocks");
                if (guids.Length > 0)
                   rbAsset = AssetDatabase.LoadAssetAtPath<BlockTypeListVariable>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }

            if (rbAsset != null)
            {
                randomBlocksProp.objectReferenceValue = rbAsset;
                Debug.Log($"SUCCESS: Assigned 'RandomBlocks' from {AssetDatabase.GetAssetPath(rbAsset)}");
            }
            else
            {
                Debug.LogError("FAILURE: Could not find 'RandomBlocks' asset!");
            }
        }
        gridSO.ApplyModifiedProperties();

        // 3. Assign ScoreVariable to GridManager
        SerializedProperty scoreProp = gridSO.FindProperty("scoreVariable");
        if (scoreProp != null && scoreProp.objectReferenceValue == null)
        {
            IntegerVariable scoreAsset = AssetDatabase.LoadAssetAtPath<IntegerVariable>("Assets/BlockBlastFeatures/ScriptableObjects/Variables/ScoreVariable.asset");
            if (scoreAsset == null)
            {
                string[] guids = AssetDatabase.FindAssets("t:IntegerVariable ScoreVariable");
                if (guids.Length > 0)
                    scoreAsset = AssetDatabase.LoadAssetAtPath<IntegerVariable>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }

            if (scoreAsset != null)
            {
                scoreProp.objectReferenceValue = scoreAsset;
                gridSO.ApplyModifiedProperties();
                Debug.Log($"SUCCESS: Assigned 'ScoreVariable' to GridManager.");
            }
        }

        // 3. Find Managers and Link
        // GridManager is already found/created above

        DragManager dragManager = dragObj.GetComponent<DragManager>();
        
        if (gridManager != null && dragManager != null)
        {
            SerializedObject dragSO = new SerializedObject(dragManager);
            dragSO.FindProperty("gridManager").objectReferenceValue = gridManager;
            dragSO.FindProperty("shapeSpawner").objectReferenceValue = spawner;
            dragSO.ApplyModifiedProperties();

            // Setup Cell Background
            string bgPath = "Assets/BlockBlastFeatures/Prefabs/CellBackground.prefab";
            if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Prefabs"))
                System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Prefabs");

            GameObject bgPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(bgPath);
            if (bgPrefab == null)
            {
                GameObject tempBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
                DestroyImmediate(tempBg.GetComponent<MeshCollider>()); // No physics needed
                tempBg.name = "CellBackground";
                
                // Material or Color adjustment
                // Since default quad uses mesh renderer, let's create a sprite based one instead for consistency
                DestroyImmediate(tempBg);
                
                tempBg = new GameObject("CellBackground");
                SpriteRenderer sr = tempBg.AddComponent<SpriteRenderer>();
                // Try to find a default sprite or create a texture
                Texture2D texture = new Texture2D(32, 32);
                for(int i=0; i<texture.width*texture.height; i++) texture.SetPixel(i%32, i/32, new Color(0.2f, 0.2f, 0.2f, 1f));
                texture.Apply();
                
                // Requires saving texture to asset to be persistent in prefab? 
                // Easier: Use the user's existing "Square" sprite if possible, or just create a texture asset.
                // For now, let's just make a simple GameObject with a SpriteRenderer and hope the user assigns a sprite, 
                // OR simpler: Create a prefab but warn user to assign sprite.
                // ACTUALLY: Let's just create a texture asset to be safe.
                
                string texPath = "Assets/BlockBlastFeatures/Textures/bg_cell.png";
                if (!System.IO.Directory.Exists("Assets/BlockBlastFeatures/Textures"))
                    System.IO.Directory.CreateDirectory("Assets/BlockBlastFeatures/Textures");
                    
                System.IO.File.WriteAllBytes(texPath, texture.EncodeToPNG());
                AssetDatabase.Refresh();
                
                Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
                sr.sprite = bgSprite;
                
                bgPrefab = PrefabUtility.SaveAsPrefabAsset(tempBg, bgPath);
                DestroyImmediate(tempBg);
            }

            // Reuse existing SerializedObject or update it if needed. 
            // Actually, we can just update the object.
            gridSO.Update(); 
            // But we might need to recreate it if we think it changed? No, it's same object.
            // Just reusing the variable name without redeclaration.
            // CAREFUL: gridSO was created for gridManager. 
            // Line 204 intent was to set properties on gridManager again.
            // So we can just use `gridSO` directly without `SerializedObject ` prefix.
            
            gridSO.FindProperty("cellBackgroundPrefab").objectReferenceValue = bgPrefab;
            gridSO.ApplyModifiedProperties();
        }

        Debug.Log("Scene Setup Complete! Created ShapeSpawner and SpawnPoints.");

        // 4. Setup Camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Undo.RecordObject(mainCam.transform, "Move Camera");
            // Grid is approx 0 to 8 on X. Center is 3.5.
            // Grid is 0 to 8 on Y. Spawners are at -3. Range is -3 to 8. Midpoint is 2.5.
            mainCam.transform.position = new Vector3(3.5f, 2.5f, -10f);
            
            Undo.RecordObject(mainCam, "Adjust Camera Size");
            // Height needed: 11 units. Half-height = 5.5. Add padding -> 8.5 to be safe and spacious.
            mainCam.orthographicSize = 8.5f;
            Debug.Log("Adjusted Main Camera to center the game board.");
        }
        // 5. Setup World Background (SpriteRenderer instead of UI Overlay) - KEEPING THIS
        GameObject bgObj = GameObject.Find("WorldBackground");
        if (bgObj == null)
        {
            bgObj = new GameObject("WorldBackground");
            Undo.RegisterCreatedObjectUndo(bgObj, "Create World Background");
            SpriteRenderer worldSr = bgObj.AddComponent<SpriteRenderer>();
            
             // Load Sprite
            string worldBgPath = "Assets/BlockBlastFeatures/Art/UI/GameplayBackground.png";
            Sprite worldBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(worldBgPath);
            if (worldBgSprite != null) worldSr.sprite = worldBgSprite;

            worldSr.sortingOrder = -100;
            bgObj.transform.position = new Vector3(3.5f, 2.5f, 10f);
            bgObj.transform.localScale = new Vector3(25f, 40f, 1f);
        }

        // 6. Setup UI HUD (Score)
        GameObject uiCanvas = GameObject.Find("CanvasUI");
        if (uiCanvas == null)
        {
            uiCanvas = new GameObject("CanvasUI");
            Canvas c = uiCanvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            // Sorting order higher than 0 to be on top of everything? UI Overlay is always on top.
            
            UnityEngine.UI.CanvasScaler cs = uiCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();
            cs.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1080, 1920);
            
            uiCanvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            Undo.RegisterCreatedObjectUndo(uiCanvas, "Create UI Canvas");
        }

        // Score Text
        Transform scoreTrans = uiCanvas.transform.Find("ScoreText");
        if (scoreTrans == null)
        {
            GameObject txtObj = new GameObject("ScoreText");
            txtObj.transform.SetParent(uiCanvas.transform, false);
            
            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            
            // Assign Font (Important!)
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (font == null)
            {
               string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset LiberationSans");
               if(fontGuids.Length > 0) font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(fontGuids[0]));
            }
            if (font != null) tmp.font = font;

            tmp.text = "0";
            tmp.fontSize = 120;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            
            // Layout
            RectTransform rt = txtObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); // Top Center
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -150); // Down a bit
            rt.sizeDelta = new Vector2(400, 150);
            
            // Add Logic
            ScoreDisplay sd = txtObj.AddComponent<ScoreDisplay>();
            SerializedObject sdSO = new SerializedObject(sd);
            sdSO.FindProperty("scoreText").objectReferenceValue = tmp;
            
            // Find Variable
            // Try specific root path or find
            IntegerVariable scoreVar = AssetDatabase.LoadAssetAtPath<IntegerVariable>("Assets/BlockBlastFeatures/ScriptableObjects/Variables/ScoreVariable.asset");
            if (scoreVar == null)
            {
                 string[] guids = AssetDatabase.FindAssets("t:IntegerVariable ScoreVariable");
                 if(guids.Length > 0) scoreVar = AssetDatabase.LoadAssetAtPath<IntegerVariable>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }
            if (scoreVar != null) sdSO.FindProperty("scoreVariable").objectReferenceValue = scoreVar;
            
            sdSO.ApplyModifiedProperties();
        }

        Debug.Log("Scene Setup Complete! Created Background and HUD.");

    }
#endif
}
