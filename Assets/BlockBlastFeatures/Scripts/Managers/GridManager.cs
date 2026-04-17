using System.Collections.Generic;
using UnityEngine;


public class GridManager : MonoBehaviour 
{
    private static Transform gridParentTransform;
    [SerializeField] private BlockTypeListVariable _randomBlocks;
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject cellBackgroundPrefab; 
    [SerializeField] private List<ShapeData> shapeDatas; 

    private Material blockMaterial;

    private void Start() 
    {
        if (grid == null) { Debug.LogError("GridManager: Grid ScriptableObject is missing!"); return; }
        if (grid.Width == 0 || grid.Height == 0) { Debug.LogError("GridManager: Grid Width or Height is 0! Please set them in the Variables."); return; }
        
        // Drag and Drop mode: Start Empty
        GridManager.gridParentTransform = new GameObject("GridContainer").transform;
        grid.ResetGridData();
        grid.SetParent(GridManager.gridParentTransform);
        grid.Initialize();
        
        // Initialize columns but don't populate blocks
        int gridWidth = grid.Width;
        int gridHeight = grid.Height;
        grid.Columns = new List<Column>(gridWidth);
        for (int i = 0; i < gridWidth; i++) 
        {
            List<Cell> colData = new(gridHeight);
            for (int j = 0; j < gridHeight; j++) 
            {
                Cell cellData = ScriptableObject.CreateInstance<Cell>(); cellData.Row = i; cellData.Col = j;
                colData.Add(cellData);    
            }
            Column columnData = ScriptableObject.CreateInstance<Column>(); columnData.ColumnIndex = i; columnData.Cells = colData; 
            grid.Columns.Add(columnData);
        }

        DrawVisualGrid();
    }

    public void SpawnInitialBlocks(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (shapeDatas == null || shapeDatas.Count == 0) break;

            // Pick a random shape
            ShapeData data = shapeDatas[Random.Range(0, shapeDatas.Count)];
            BlockType color = _randomBlocks.Items[Random.Range(0, _randomBlocks.Items.Count)];

            // Find a valid spot (simple trial and error for initial setup)
            Vector2Int randomPos = new Vector2Int(Random.Range(1, grid.Width - 1), Random.Range(1, grid.Height - 1));
            
            // Try to place it if valid
            if (CanPlaceAt(data, randomPos))
            {
                foreach (var offset in data.columns)
                {
                    int tx = randomPos.x + offset.x;
                    int ty = randomPos.y + offset.y;
                    
                    Block b = grid.CreateBlock(tx, ty, new Vector2(tx, ty), color);
                    if (b != null)
                    {
                        b.Init(color, grid);
                        AdjustBlockScale(b);
                        
                        // Apply Glow Material
                        var sr = b.GetComponent<SpriteRenderer>();
                        if (sr != null && blockMaterial != null) sr.material = blockMaterial;
                    }
                }
            }
        }
    }

    private bool CanPlaceAt(ShapeData data, Vector2Int pos)
    {
        if (data == null || grid == null || grid.Columns == null) return false;

        foreach (var offset in data.columns)
        {
            int tx = pos.x + offset.x;
            int ty = pos.y + offset.y;
            
            // Bounds check
            if (tx < 0 || tx >= grid.Width || ty < 0 || ty >= grid.Height) return false;
            
            // List size safety check
            if (tx >= grid.Columns.Count || ty >= grid.Columns[tx].Cells.Count) return false;

            if (grid.Columns[tx].Cells[ty].Block != null) return false;
        }
        return true;
    }

    private void DrawVisualGrid()
    {
        if (cellBackgroundPrefab == null) return;

        // Load the rounded sprite for the background cells
        Sprite roundedSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/BlockBlastFeatures/Textures/Untitled.png");

        GameObject bgContainer = new GameObject("BackgroundLayer");
        bgContainer.transform.SetParent(GridManager.gridParentTransform);
        bgContainer.transform.localPosition = Vector3.zero;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                GameObject bg = Instantiate(cellBackgroundPrefab, bgContainer.transform);
                bg.transform.position = new Vector3(x, y, 0);
                
                // Ensure it's behind blocks
                SpriteRenderer sr = bg.GetComponent<SpriteRenderer>();
                if (sr != null) 
                {
                    sr.sortingOrder = -10;
                    
                    // Set a darker, professional color for the grid (navy/dark gray)
                    sr.color = new Color(0.12f, 0.12f, 0.2f, 0.7f); 
                    
                    // Set the rounded sprite if found
                    if (roundedSprite != null) sr.sprite = roundedSprite;
                    
                    // Auto-Scale to fill 1x1 unit
                    if (sr.sprite != null)
                    {
                        float spriteWidth = sr.sprite.bounds.size.x;
                        float scaleFactor = 1f / spriteWidth; // Spacing is 1.0
                        bg.transform.localScale = Vector3.one * (scaleFactor * 0.96f); 
                    }
                }
            }
        }
    }

    public void AdjustBlockScale(Block block)
    {
        SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            float spriteWidth = sr.sprite.bounds.size.x;
            float scaleFactor = 1f / spriteWidth;
            // Match the background cell size so it fits perfectly inside
            block.transform.localScale = Vector3.one * (scaleFactor * 0.96f); 
        }
    }

    public bool IsValidPlacement(Shape shape, Vector2 worldPos, out Vector2Int gridStartPos)
    {
        gridStartPos = Vector2Int.zero;
        
        // Convert worldPos to nearest grid coordinate (assuming 1 unit = 1 block)
        // Adjust for grid offset if necessary. Assuming Grid starts at 0,0 for now or handling offset explicitly.
        int x = Mathf.RoundToInt(worldPos.x); // Assuming blocks are 1x1 and grid starts at integer coords
        int y = Mathf.RoundToInt(worldPos.y);
        
        // The shape's pivot is usually center. The worldPos passed is the shape's center.
        // But Shape blocks are 'columns' relative to center.
        
        foreach (var offset in shape.Data.columns)
        {
            int targetX = x + offset.x;
            int targetY = y + offset.y;
            
            if (targetX < 0 || targetX >= grid.Width || targetY < 0 || targetY >= grid.Height) return false;
            
            // Check if cell is occupied
            if (grid.Columns[targetX].Cells[targetY].Block != null) return false;
        }
        
        gridStartPos = new Vector2Int(x, y);
        return true;
    }

    public void PlaceShape(Shape shape, Vector2Int gridStartPos)
    {
        int shapeBlockCount = 0;
        foreach (var block in shape.GetBlocks())
        {
            // Block local pos is the offset
            Vector2Int offset = new Vector2Int((int)block.transform.localPosition.x, (int)block.transform.localPosition.y);
            int targetX = gridStartPos.x + offset.x;
            int targetY = gridStartPos.y + offset.y;
            
            // Create a real Grid Block here (or transfer the visual one)
            // Transferring is better for performance, but we need to re-init it with the Grid
            
            if (GridManager.gridParentTransform != null)
                block.transform.SetParent(GridManager.gridParentTransform); // Re-parent to Grid Container
            
            block.transform.position = new Vector3(targetX, targetY, 0);
            block.Row = targetX;
            block.Col = targetY;
            block.Init(shape.ColorType, grid); 
            AdjustBlockScale(block); // Apply Visual Scaling
            
            grid.Columns[targetX].Cells[targetY].Block = block;
            shapeBlockCount++;
        }

        // 1. Reward points for placing the shape
        if (scoreVariable != null) scoreVariable.Value += (shapeBlockCount * pointsPerPlacedBlock);
        
        CheckLines();
    }

    private void CheckLines()
    {
        List<int> rowsToClear = new List<int>();
        List<int> colsToClear = new List<int>();

        // Check Rows
        for (int j = 0; j < grid.Height; j++)
        {
            bool isFull = true;
            for (int i = 0; i < grid.Width; i++)
            {
                if (grid.Columns[i].Cells[j].Block == null)
                {
                    isFull = false;
                    break;
                }
            }
            if (isFull) rowsToClear.Add(j);
        }

        // Check Columns
        for (int i = 0; i < grid.Width; i++)
        {
            bool isFull = true;
            for (int j = 0; j < grid.Height; j++)
            {
                if (grid.Columns[i].Cells[j].Block == null)
                {
                    isFull = false;
                    break;
                }
            }
            if (isFull) colsToClear.Add(i);
        }

        if (rowsToClear.Count > 0 || colsToClear.Count > 0)
        {
            ClearLines(rowsToClear, colsToClear);
        }
        else
        {
            comboCount = 0; // Reset combo if move didn't clear anything
        }
    }

    [Header("Scoring")]
    [SerializeField] private IntegerVariable scoreVariable; 
    [SerializeField] private int pointsPerPlacedBlock = 10;
    [SerializeField] private int pointsPerClearedBlock = 15;
    [SerializeField] private int pointsPerLineBonus = 100;
    [SerializeField] private int comboBonusMultiplier = 80;
    [SerializeField] private int colorMatchBonusValue = 500;
    [SerializeField] private int allClearBonusValue = 2000;

    [Header("Effects")]
    [SerializeField] private AudioEventChannel sfxEventChannel;
    [SerializeField] private AudioClip lineClearSFX;
    [SerializeField] private ParticleSystemEventChannel particleEffectChannel;
    [SerializeField] private ParticleSystem blastParticlePrefab; 
    [SerializeField] private InGameUIManager uiManager;

    private void ClearLines(List<int> rows, List<int> cols)
    {
        StartCoroutine(ClearLinesRoutine(rows, cols));
    }

    private int comboCount = 0; // Track consecutive clears
    public int ComboCount => comboCount;

    private System.Collections.IEnumerator ClearLinesRoutine(List<int> rows, List<int> cols)
    {
        List<Block> blocksToDestroy = new List<Block>();
        
        // 1. Identify blocks
        foreach (int rowY in rows)
        {
            for (int i = 0; i < grid.Width; i++)
            {
                Block b = grid.Columns[i].Cells[rowY].Block;
                if (b != null && !blocksToDestroy.Contains(b)) blocksToDestroy.Add(b);
            }
        }
        foreach (int colX in cols)
        {
            for (int j = 0; j < grid.Height; j++)
            {
                Block b = grid.Columns[colX].Cells[j].Block;
                if (b != null && !blocksToDestroy.Contains(b)) blocksToDestroy.Add(b);
            }
        }

        // --- Dynamic Scoring Logic ---
        int baseScore = blocksToDestroy.Count * pointsPerClearedBlock;
        int linesCount = rows.Count + cols.Count;
        int lineBonus = 0;
        
        // Multi-line Bonus (Exponential-ish)
        if (linesCount > 0)
        {
            lineBonus = (int)(Mathf.Pow(2, linesCount - 1) * pointsPerLineBonus);
        }

        // Color Match Bonus
        int currentColorBonus = 0;
        // Check Rows for Color Match
        foreach (int r in rows)
        {
            BlockType firstType = grid.Columns[0].Cells[r].Block?.Type;
            bool match = true;
            if (firstType == null) match = false;
            else
            {
                for (int x = 1; x < grid.Width; x++)
                {
                   if (grid.Columns[x].Cells[r].Block?.Type != firstType) { match = false; break; }
                }
            }
            if (match) currentColorBonus += colorMatchBonusValue;
        }
        // Check Cols for Color Match
        foreach (int c in cols)
        {
            BlockType firstType = grid.Columns[c].Cells[0].Block?.Type;
            bool match = true;
            if (firstType == null) match = false;
            else
            {
                for (int y = 1; y < grid.Height; y++)
                {
                   if (grid.Columns[c].Cells[y].Block?.Type != firstType) { match = false; break; }
                }
            }
            if (match) currentColorBonus += colorMatchBonusValue;
        }
        
        // Combo Logic
        comboCount++;
        int comboBonus = (comboCount - 1) * comboBonusMultiplier; 
        
        // --- Trigger UI Effect ---
        if (uiManager != null && blocksToDestroy.Count > 0)
        {
            // Calculate a central position for the effect
            Vector3 avgPos = Vector3.zero;
            foreach (var b in blocksToDestroy) avgPos += b.transform.position;
            avgPos /= blocksToDestroy.Count;
            
            uiManager.ShowCombo(comboCount, avgPos);
        }

        Debug.Log($"Score: Base{baseScore} + Line{lineBonus} + Color{currentColorBonus} + Combo{comboBonus} (x{comboCount})");

        int totalScoreGain = baseScore + lineBonus + comboBonus + currentColorBonus;

        
        // 3. Play Sound & Visuals
        if (sfxEventChannel != null && lineClearSFX != null) sfxEventChannel.Raise(lineClearSFX);

        foreach (Block b in blocksToDestroy)
        {
            if (b == null) continue;
            // Pop Animation
            StartCoroutine(SimpleTween.ScalePop(b.transform, Vector3.one * 1.25f, 0.2f));
            
            if (particleEffectChannel != null && b.Type.BlockBlastEffect != null)
            {
                particleEffectChannel.Raise(b.Type.BlockBlastEffect, b.transform.position);
            }
        }

        yield return new WaitForSeconds(0.25f);

        // 5. Logical Destruction and All Clear Check
        foreach (Block b in blocksToDestroy)
        {
            if (b != null) grid.DestroyBlock(b);
        }

        // Check All Clear
        bool isAllClear = true;
        for (int i = 0; i < grid.Width; i++)
        {
            for (int j = 0; j < grid.Height; j++)
            {
                if (grid.Columns[i].Cells[j].Block != null)
                {
                    isAllClear = false;
                    break;
                }
            }
            if (!isAllClear) break;
        }

        if (isAllClear)
        {
            totalScoreGain += allClearBonusValue;
            Debug.Log($"ALL CLEAR! +{allClearBonusValue}");
        }

        if (scoreVariable != null) scoreVariable.Value += totalScoreGain;
    }

    public void RearrangeColumns() 
    {
        foreach (Column column in grid.ModifiedColumns) 
        {
            for (int i = 0; i < column.Cells.Count; i++) 
            {
                if (column.Cells[i].Block == null) 
                {
                    int j = i + 1;
                    while (j < column.Cells.Count && column.Cells[j].Block == null) 
                    {
                        j++;
                    }
                    if (j < column.Cells.Count) {
                        if (column.Cells[j].Block is IFallable fallableBlock && column.Cells[j].Block != null) 
                        {
                            fallableBlock.Fall(i);
                            column.Cells[j].Block.Col = i;
                            column.Cells[i].Block = column.Cells[j].Block;
                            column.Cells[j].Block = null;
                        }
                    }
                }
            }
        }
        FillColumns();
    }

    public void FillColumns() {
        foreach (Column column in grid.ModifiedColumns) 
        {
            for (int i = FindModifiablePortionIndex(column); i < column.Cells.Count; i++) 
            {
                if (column.Cells[i].Block == null) 
                 {
                    int randomNumber = Random.Range(0, _randomBlocks.Items.Count);
                    Block block = grid.CreateBlock(column.ColumnIndex, i, new Vector2(column.ColumnIndex, grid.Height + i), _randomBlocks.Items[randomNumber]);
                    if (block is IFallable fallableBlock) {
                        fallableBlock.Fall(i);
                    }
                }
            }
        }
        SetConnectedBlocks();
        grid.ModifiedColumns.Clear();
    }

    private int FindModifiablePortionIndex(Column column) 
    {
        int index = 0;
        for (int i = column.Cells.Count - 1; i >= 0; i--) 
        {
            if (column.Cells[i].Block != null && column.Cells[i].Block is not IFallable) 
            {
                if (i + 1 <= column.Cells.Count) 
                {
                    index = i;
                    break;
                }
            }
        }
        return index;
    }

    private void SetConnectedBlocks() {
        List<Block> processedBlocks = new();

        for (int i = 0; i < grid.Width; i++) {
            for (int j = 0; j < grid.Height; j++) {

                Block block = grid.Columns[i].Cells[j].Block;

                if (block is ITappable && !processedBlocks.Contains(block)) {
                    List<Block> connectedBlocks = grid.FindConnectedBlocks(block.Row, block.Col, block.Type);

                    foreach (Block connectedBlock in connectedBlocks) {
                        processedBlocks.Add(connectedBlock);
                        if (connectedBlock is ITappable tappableBlock2) {
                            tappableBlock2.SetConnectedBlock(connectedBlocks);
                        }
                    }
                }
            }
        }
    }

    public bool CanPlaceAnyShape(List<Shape> activeShapes)
    {
        if (activeShapes == null || activeShapes.Count == 0) return true;

        foreach (var shape in activeShapes)
        {
            if (CanPlaceShapeSomewhere(shape)) return true;
        }
        return false;
    }

    public bool CanPlaceShapeSomewhere(Shape shape)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                if (CheckPlacementAt(shape, x, y)) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Clears a center area (4x4) to allow the game to continue after a "Watch Ad" event.
    /// </summary>
    public void ClearForContinue()
    {
        int startX = Mathf.Max(0, grid.Width / 2 - 2);
        int startY = Mathf.Max(0, grid.Height / 2 - 2);
        int endX = Mathf.Min(grid.Width, startX + 4);
        int endY = Mathf.Min(grid.Height, startY + 4);

        for (int x = startX; x < endX; x++)
        {
            for (int y = startY; y < endY; y++)
            {
                Block b = grid.Columns[x].Cells[y].Block;
                if (b != null)
                {
                    grid.DestroyBlock(b);
                }
            }
        }
        
        Debug.Log($"[GridManager] Continue alanı temizlendi: ({startX},{startY}) -> ({endX},{endY})");
    }

    private bool CheckPlacementAt(Shape shape, int x, int y)
    {
        foreach (var offset in shape.Data.columns)
        {
            int targetX = x + offset.x;
            int targetY = y + offset.y;

            if (targetX < 0 || targetX >= grid.Width || targetY < 0 || targetY >= grid.Height) return false;
            if (grid.Columns[targetX].Cells[targetY].Block != null) return false;
        }
        return true;
    }

    public List<Vector2Int> GetLineGaps()
    {
        List<Vector2Int> gaps = new List<Vector2Int>();
        
        // Scan Rows
        for (int y = 0; y < grid.Height; y++)
        {
            int emptyCount = 0;
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.Columns[x].Cells[y].Block == null) emptyCount++;
            }
            if (emptyCount > 0 && emptyCount <= 8) gaps.Add(new Vector2Int(emptyCount, 0)); // 0 for Row
        }

        // Scan Cols
        for (int x = 0; x < grid.Width; x++)
        {
            int emptyCount = 0;
            for (int y = 0; y < grid.Height; y++)
            {
                if (grid.Columns[x].Cells[y].Block == null) emptyCount++;
            }
            if (emptyCount > 0 && emptyCount <= 8) gaps.Add(new Vector2Int(emptyCount, 1)); // 1 for Col
        }

        return gaps;
    }

    private void OnDisable() {
        grid.ResetGridData();
    }

}
