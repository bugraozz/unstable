using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class ShapeDataGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Block Blast/Generate All Shapes (Block Blast Style)")]
    public static void Generate()
    {
        string path = "Assets/BlockBlastFeatures/ScriptableObjects/Shapes";
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        // 1. Dots & Lines
        CreateShape(path, "Dot", new List<Vector2Int> { Vector2Int.zero });
        
        CreateShape(path, "Horiz_2", new List<Vector2Int> { new Vector2Int(0, 0), new Vector2Int(1, 0) });
        CreateShape(path, "Horiz_3", new List<Vector2Int> { new Vector2Int(-1, 0), Vector2Int.zero, new Vector2Int(1, 0) });
        CreateShape(path, "Horiz_4", new List<Vector2Int> { new Vector2Int(-1, 0), Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(2, 0) });
        CreateShape(path, "Horiz_5", new List<Vector2Int> { new Vector2Int(-2, 0), new Vector2Int(-1, 0), Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(2, 0) });
        
        CreateShape(path, "Vert_2", new List<Vector2Int> { new Vector2Int(0, 0), new Vector2Int(0, 1) });
        CreateShape(path, "Vert_3", new List<Vector2Int> { new Vector2Int(0, -1), Vector2Int.zero, new Vector2Int(0, 1) });
        CreateShape(path, "Vert_4", new List<Vector2Int> { new Vector2Int(0, -1), Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2) });
        CreateShape(path, "Vert_5", new List<Vector2Int> { new Vector2Int(0, -2), new Vector2Int(0, -1), Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2) });

        // 2. Squares
        CreateShape(path, "Square_2x2", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) });
        CreateShape(path, "Square_3x3", new List<Vector2Int> { 
            new Vector2Int(-1,-1), new Vector2Int(0,-1), new Vector2Int(1,-1),
            new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0),
            new Vector2Int(-1, 1), new Vector2Int(0, 1), new Vector2Int(1, 1)
        });

        // 3. L-Shapes (Small 2x2)
        CreateShape(path, "SmallL_UR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(1, 0) });
        CreateShape(path, "SmallL_UL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(-1, 0) });
        CreateShape(path, "SmallL_DR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(1, 0) });
        CreateShape(path, "SmallL_DL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(-1, 0) });

        // 4. L-Shapes (Medium 3x2 / 2x3)
        CreateShape(path, "L_3x2_UR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(1, 0) });
        CreateShape(path, "L_3x2_UL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(-1, 0) });
        CreateShape(path, "L_3x2_DR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, -2), new Vector2Int(1, 0) });
        CreateShape(path, "L_3x2_DL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, -2), new Vector2Int(-1, 0) });
        
        CreateShape(path, "L_2x3_UR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(0, 1) });
        CreateShape(path, "L_2x3_UL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(-1, 0), new Vector2Int(-2, 0), new Vector2Int(0, 1) });
        CreateShape(path, "L_2x3_DR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(0, -1) });
        CreateShape(path, "L_2x3_DL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(-1, 0), new Vector2Int(-2, 0), new Vector2Int(0, -1) });

        // 5. Big L (3x3 corner)
        CreateShape(path, "BigL_UR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(1, 0), new Vector2Int(2, 0) });
        CreateShape(path, "BigL_UL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(-1, 0), new Vector2Int(-2, 0) });
        CreateShape(path, "BigL_DR", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, -2), new Vector2Int(1, 0), new Vector2Int(2, 0) });
        CreateShape(path, "BigL_DL", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, -2), new Vector2Int(-1, 0), new Vector2Int(-2, 0) });

        // 6. T-Shapes
        CreateShape(path, "T_Standard", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) });
        CreateShape(path, "T_Down", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1) });
        CreateShape(path, "T_Left", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(-1, 0) });
        CreateShape(path, "T_Right", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(1, 0) });

        // 7. S / Z
        CreateShape(path, "S_Shape", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, -1) });
        CreateShape(path, "Z_Shape", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(-1, 0), new Vector2Int(0, -1), new Vector2Int(1, -1) });
        CreateShape(path, "S_Vert", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, -1) });
        CreateShape(path, "Z_Vert", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(-1, -1) });

        // 8. Plus (+)
        CreateShape(path, "Plus", new List<Vector2Int> { Vector2Int.zero, new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Tetris shapes for 'Block Blast' generated successfully!");
    }

    private static void CreateShape(string path, string name, List<Vector2Int> coords)
    {
        ShapeData asset = ScriptableObject.CreateInstance<ShapeData>();
        asset.columns = coords;
        
        string assetPath = $"{path}/{name}.asset";
        // Overwrite if exists
        AssetDatabase.CreateAsset(asset, assetPath);
    }

    [MenuItem("Tools/Block Blast/Update Shape List in RuntimeSetup")]
    public static void UpdateShapeList()
    {
        // Find the RuntimeSceneSetup prefab or instance
        // Best way is to find the asset in the project
        string[] guids = AssetDatabase.FindAssets("t:Prefab RuntimeSceneSetup");
        if (guids.Length == 0)
        {
            Debug.LogError("RuntimeSceneSetup prefab bulunamadı!");
            return;
        }

        string prefabPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        RuntimeSceneSetup setup = prefab.GetComponent<RuntimeSceneSetup>();

        if (setup != null)
        {
            SerializedObject so = new SerializedObject(setup);
            SerializedProperty shapeDatasProp = so.FindProperty("shapeDatas");

            // Find all ShapeData in the folder
            string[] shapeGuids = AssetDatabase.FindAssets("t:ShapeData", new[] { "Assets/BlockBlastFeatures/ScriptableObjects/Shapes" });
            
            shapeDatasProp.ClearArray();
            shapeDatasProp.arraySize = shapeGuids.Length;

            for (int i = 0; i < shapeGuids.Length; i++)
            {
                string sPath = AssetDatabase.GUIDToAssetPath(shapeGuids[i]);
                ShapeData data = AssetDatabase.LoadAssetAtPath<ShapeData>(sPath);
                shapeDatasProp.GetArrayElementAtIndex(i).objectReferenceValue = data;
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(prefab);
            AssetDatabase.SaveAssets();
            Debug.Log($"Shape listesi güncellendi! Toplam: {shapeGuids.Length} şekil.");
        }
    }
#endif
}
