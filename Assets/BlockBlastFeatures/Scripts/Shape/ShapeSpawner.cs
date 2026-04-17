using System.Collections.Generic;
using UnityEngine;

public class ShapeSpawner : MonoBehaviour
{
    [SerializeField] private List<ShapeData> shapeDatas;
    [SerializeField] private BlockTypeListVariable blockTypes; // Use the existing variable for colors
    [SerializeField] private BlockLifecycleManager lifecycleManager;
    [SerializeField] private Transform[] spawnPoints; 
    [SerializeField] private Shape shapePrefab; 
    [SerializeField] private GridManager gridManager;

    private Material blockMaterial;
    private List<Shape> currentShapes = new List<Shape>();

    private void Start()
    {
        // Force spawner to origin (0,0,0) to stay aligned with platform reset
        transform.position = Vector3.zero;
        SpawnShapes();
    }

    public void SpawnShapes()
    {
        int spawnPointCount = (spawnPoints != null) ? spawnPoints.Length : 0;
        int dataCount = (shapeDatas != null) ? shapeDatas.Count : 0;
        int blockTypeCount = (blockTypes != null && blockTypes.Items != null) ? blockTypes.Items.Count : 0;

        Debug.Log($"[ShapeSpawner] SpawnShapes started. SpawnPoints: {spawnPointCount}, ShapeDatas: {dataCount}, BlockTypes: {blockTypeCount}");

        if (spawnPointCount == 0)
        {
            Debug.LogError("[ShapeSpawner] No spawn points assigned! Cannot spawn shapes.");
            return;
        }

        if (dataCount == 0)
        {
            Debug.LogError("[ShapeSpawner] shapeDatas list is empty! Add ShapeData assets to the spawner.");
            return;
        }

        if (blockTypeCount == 0)
        {
            Debug.LogError("[ShapeSpawner] blockTypes list is empty! Cannot assign colors to shapes.");
            return;
        }

        // Clear existing
        foreach(var shape in currentShapes)
        {
            if(shape != null) Destroy(shape.gameObject);
        }
        currentShapes.Clear();

        bool useSmartLogic = gridManager != null && gridManager.ComboCount > 0;
        List<Vector2Int> gaps = useSmartLogic ? gridManager.GetLineGaps() : new List<Vector2Int>();
        
        Vector2Int targetGap = useSmartLogic && gaps.Count > 0 ? gaps[Random.Range(0, gaps.Count)] : new Vector2Int(-1, -1);

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
            {
                Debug.LogWarning($"[ShapeSpawner] SpawnPoint at index {i} is NULL!");
                continue;
            }

            ShapeData selectedData = null;

            // Smart Logic: First two shapes complete a line
            if (useSmartLogic && targetGap.x > 0 && i < 2)
            {
                if (i == 0) // First shape: between 1 and Gap-1
                {
                    int s1 = Random.Range(1, targetGap.x); 
                    selectedData = GetShapeWithCriteria(s1, targetGap.y);
                }
                else // Second shape: Exact remainder
                {
                    int s2 = targetGap.x - (int)currentShapes[0].Data.columns.Count;
                    if (s2 <= 0) s2 = 1; // Safety
                    selectedData = GetShapeWithCriteria(s2, targetGap.y);
                }
            }

            // Fallback to random if no smart data picked
            if (selectedData == null)
            {
                selectedData = GetWeightedRandomShape();
            }

            if (selectedData == null) { Debug.LogError($"[ShapeSpawner] selectedData is null for index {i}!"); continue; }

            BlockType color = blockTypes.Items[Random.Range(0, blockTypeCount)];
            Shape newShape = Instantiate(shapePrefab, spawnPoints[i].position, Quaternion.identity);
            Debug.Log($"[ShapeSpawner] Instantiated shape {i} ({selectedData.name}) at world position {spawnPoints[i].position}");
            
            newShape.transform.SetParent(spawnPoints[i], false); // CRITICAL: false to ensure local pos (0,0) before offset
            newShape.Init(selectedData, color, lifecycleManager, blockMaterial);
            
            float trayScale = 0.8f; // Classic Block Blast scale for tray
            newShape.transform.localScale = Vector3.one * trayScale;
            Vector2 offset = newShape.GetCenterOffset();
            newShape.transform.localPosition = -new Vector3(offset.x * trayScale, offset.y * trayScale, 0);
            
            Debug.Log($"[ShapeSpawner] Shape {i} set at localPos {newShape.transform.localPosition} with scale {newShape.transform.localScale}");
            currentShapes.Add(newShape);
        }

        CheckGameOver();
        Debug.Log($"[ShapeSpawner] SpawnShapes finished. Successfully spawned {currentShapes.Count} shapes.");
    }

    private void CheckGameOver()
    {
        if (gridManager == null) return;
        
        bool anyMovePossible = false;
        foreach (var shape in currentShapes)
        {
            if (shape == null) continue;
            
            bool canPlace = gridManager.CanPlaceShapeSomewhere(shape);
            if (canPlace) anyMovePossible = true;
            
            // Visual Feedback: Gray out if not placeable
            SetShapePlaceableVisual(shape, canPlace);
        }

        if (!anyMovePossible && currentShapes.Count > 0)
        {
            Debug.Log("<color=red>GAME OVER! No more moves possible.</color>");
            var ui = FindFirstObjectByType<InGameUIManager>();
            if (ui != null) ui.ShowGameOver();
        }
    }

    private void SetShapePlaceableVisual(Shape shape, bool isPlaceable)
    {
        float targetAlpha = isPlaceable ? 1.0f : 0.4f;
        foreach (var block in shape.GetBlocks())
        {
            SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = targetAlpha;
                sr.color = c;
            }
        }
    }

    private ShapeData GetWeightedRandomShape()
    {
        if (shapeDatas == null || shapeDatas.Count == 0) return null;

        float totalWeight = 0;
        List<(ShapeData data, float weight)> weightedShapes = new List<(ShapeData, float)>();

        foreach (var data in shapeDatas)
        {
            float weight = 0.5f; // Very low for dots/tiny
            int size = data.columns.Count;
            string name = data.name.ToLower();

            if (name.Contains("square_3x3")) weight = 200f; // Massive boost (from 50)
            else if (name.Contains("square_2x2")) weight = 150f; 
            else if (size >= 5) weight = 80f; // Big L's and long lines
            else if (size >= 3) weight = 30f; 
            else if (size >= 2) weight = 10f; 

            weightedShapes.Add((data, weight));
            totalWeight += weight;
        }

        float randomVal = Random.Range(0, totalWeight);
        float currentSum = 0;

        foreach (var item in weightedShapes)
        {
            currentSum += item.weight;
            if (randomVal <= currentSum) return item.data;
        }

        return shapeDatas[Random.Range(0, shapeDatas.Count)];
    }

    private ShapeData GetShapeWithCriteria(int targetSize, int orientation)
    {
        List<ShapeData> candidates = shapeDatas.FindAll(s => s.columns.Count == targetSize);
        if (candidates.Count == 0) return null;

        // Try to match orientation if possible (Block Blast feel)
        // orientation: 0 = Row (needs horizontal-ish), 1 = Col (needs vertical-ish)
        List<ShapeData> bestCandidates = candidates.FindAll(s => {
            bool isHorizontal = IsHorizontal(s);
            return orientation == 0 ? isHorizontal : !isHorizontal;
        });

        if (bestCandidates.Count > 0) return bestCandidates[Random.Range(0, bestCandidates.Count)];
        return candidates[Random.Range(0, candidates.Count)];
    }

    private bool IsHorizontal(ShapeData data)
    {
        if (data.columns.Count <= 1) return true;
        int width = 0, height = 0;
        foreach(var c in data.columns)
        {
            if (Mathf.Abs(c.x) > width) width = Mathf.Abs(c.x);
            if (Mathf.Abs(c.y) > height) height = Mathf.Abs(c.y);
        }
        return width >= height;
    }

    public void OnShapePlaced(Shape shape)
    {
        currentShapes.Remove(shape);
        if (currentShapes.Count == 0)
        {
            SpawnShapes();
        }
        else
        {
            CheckGameOver();
        }
    }
}
