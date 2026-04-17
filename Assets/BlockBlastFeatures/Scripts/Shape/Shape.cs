using System.Collections.Generic;
using UnityEngine;

public class Shape : MonoBehaviour
{
    public ShapeData Data { get; private set; }
    public BlockType ColorType { get; private set; }
    public bool IsPlaced { get; set; } = false;
    
    // List of visual Block objects that make up this shape
    private List<Block> currentBlocks = new List<Block>();
    
    public void Init(ShapeData data, BlockType type, BlockLifecycleManager lifecycleManager, Material blockMaterial = null)
    {
        if (data == null) { Debug.LogError("[Shape] Init called with NULL ShapeData!"); return; }
        Debug.Log($"[Shape] Init called. Data: {data.name}, Columns: {data.columns.Count}, BlockType: {type.name}");
        
        Data = data;
        ColorType = type;
        
        // Clear existing if any (pooling logic might be needed later)
        foreach(var block in currentBlocks)
        {
            lifecycleManager.DestroyBlock(block);
        }
        currentBlocks.Clear();
        
        // Create blocks based on Data
        int blockCount = 0;
        foreach(var coord in Data.columns)
        {
            Block block = lifecycleManager.CreateBlock(type, null); // Grid is null initially as it's not on the grid yet
            block.transform.SetParent(transform, false); // CRITICAL: false to ensure local position (0,0,0) or coord
            block.transform.localPosition = new Vector3(coord.x, coord.y, 0);
            
            // Ensure Collider exists (CRITICAL for Drag/Raycast)
            BoxCollider2D boxCol = block.GetComponent<BoxCollider2D>();
            if (boxCol == null)
            {
                boxCol = block.gameObject.AddComponent<BoxCollider2D>();
                // We leave the size as auto-calculated by Unity, or manually sync it to sprite bounds
                if (block.GetComponent<SpriteRenderer>() != null && block.GetComponent<SpriteRenderer>().sprite != null)
                {
                    Vector2 spriteSize = block.GetComponent<SpriteRenderer>().sprite.bounds.size;
                    boxCol.size = spriteSize * 0.95f; // 95% of the visual sprite size for precise clicking
                }
            }
            
            // CRITICAL: Make it a trigger so it doesn't physically push the platform while in the tray or when being dragged
            // We must do this even if the prefab already had a collider!
            boxCol.isTrigger = true;

            // Apply Visual Polish
            var srBlock = block.GetComponent<SpriteRenderer>();
            if (srBlock != null)
            {
                // Safety: Fallback to default material if none provided or pink
                if (blockMaterial != null) srBlock.material = blockMaterial;
                srBlock.sortingOrder = 2000; // Force to the very front
            }
            
            // Visual Scale Logic (Force exactly 1.0 world unit wide relative to shape)
            if (srBlock != null && srBlock.sprite != null)
            {
               float sw = srBlock.sprite.bounds.size.x;
               if (sw < 0.01f) sw = 1.0f;
               
               // Target 1.0 unit wide in local space of Shape for perfect classic proportions
               float targetLocalSize = 1.0f; 
               float scaleFactor = targetLocalSize / sw;
               
               block.transform.localScale = Vector3.one * scaleFactor; 
               
               if (blockCount == 0) Debug.Log($"[Shape] B0 WorldScale: {block.transform.lossyScale}, Spr: {srBlock.sprite.name}");
            }
            else
            {
                block.transform.localScale = Vector3.one; 
                Debug.LogWarning($"[Shape] Block created with NULL sprite! Check BlockType: {type.name}");
            }

            currentBlocks.Add(block);
            blockCount++;
        }
        Debug.Log($"[Shape] Successfully created {blockCount} blocks for shape {Data.name}.");
    }

    public List<Block> GetBlocks()
    {
        return currentBlocks;
    }

    public Vector2 GetCenterOffset()
    {
        if (Data == null || Data.columns.Count == 0) return Vector2.zero;

        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;

        foreach (var coord in Data.columns)
        {
            if (coord.x < minX) minX = coord.x;
            if (coord.x > maxX) maxX = coord.x;
            if (coord.y < minY) minY = coord.y;
            if (coord.y > maxY) maxY = coord.y;
        }

        return new Vector2((minX + maxX) / 2f, (minY + maxY) / 2f);
    }
}
