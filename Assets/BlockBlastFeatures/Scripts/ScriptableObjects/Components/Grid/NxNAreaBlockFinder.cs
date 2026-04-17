using System.Collections.Generic;
using UnityEngine;

public class NxNAreaBlockFinder
{
    public List<Block> FindNxNAreaBlocks(Block block, Grid grid, int n)
    {
        List<Block> areaBlocks = new List<Block>();
        int range = n / 2;
        int startX = Mathf.Max(0, block.Row - range);
        int endX = Mathf.Min(grid.Width - 1, block.Row + range);
        int startY = Mathf.Max(0, block.Col - range);
        int endY = Mathf.Min(grid.Height - 1, block.Col + range);

        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                Block b = grid.Columns[x].Cells[y].Block;
                if (b != null)
                {
                    areaBlocks.Add(b);
                }
            }
        }

        return areaBlocks;
    }
}
