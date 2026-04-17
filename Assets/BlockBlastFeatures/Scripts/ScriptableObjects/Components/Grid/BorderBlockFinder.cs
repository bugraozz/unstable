using System.Collections.Generic;
using UnityEngine;

public class BorderBlockFinder
{
    public List<Block> FindBorderBlocks(List<Block> connectedBlocks, Grid grid)
    {
        List<Block> borderBlocks = new List<Block>();
        HashSet<Block> connectedSet = new HashSet<Block>(connectedBlocks);
        HashSet<Block> processed = new HashSet<Block>();

        foreach (Block block in connectedBlocks)
        {
            int x = block.Row;
            int y = block.Col;

            CheckNeighbor(x + 1, y, grid, connectedSet, processed, borderBlocks);
            CheckNeighbor(x - 1, y, grid, connectedSet, processed, borderBlocks);
            CheckNeighbor(x, y + 1, grid, connectedSet, processed, borderBlocks);
            CheckNeighbor(x, y - 1, grid, connectedSet, processed, borderBlocks);
        }

        return borderBlocks;
    }

    private void CheckNeighbor(int x, int y, Grid grid, HashSet<Block> connectedSet, HashSet<Block> processed, List<Block> borderBlocks)
    {
        if (x >= 0 && x < grid.Width && y >= 0 && y < grid.Height)
        {
            Block neighbor = grid.Columns[x].Cells[y].Block;
            if (neighbor != null && !connectedSet.Contains(neighbor) && !processed.Contains(neighbor))
            {
                borderBlocks.Add(neighbor);
                processed.Add(neighbor);
            }
        }
    }
}
