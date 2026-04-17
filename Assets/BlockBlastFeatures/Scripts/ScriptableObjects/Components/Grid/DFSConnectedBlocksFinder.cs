using System.Collections.Generic;
using UnityEngine;

public class DFSConnectedBlocksFinder
{
    private bool[,] visited;

    public List<Block> FindConnectedBlocks(int x, int y, Grid grid, BlockType targetType)
    {
        visited = new bool[grid.Width, grid.Height];
        List<Block> connectedBlocks = new List<Block>();

        Stack<Block> stack = new Stack<Block>();
        Block startBlock = grid.Columns[x].Cells[y].Block;

        if (startBlock != null && startBlock.Type == targetType)
        {
            stack.Push(startBlock);
        }

        while (stack.Count > 0)
        {
            Block current = stack.Pop();
            int cx = current.Row;
            int cy = current.Col;

            if (visited[cx, cy]) continue;
            visited[cx, cy] = true;
            connectedBlocks.Add(current);

            // Check neighbors (up, down, left, right)
            CheckNeighbor(cx + 1, cy, grid, targetType, stack);
            CheckNeighbor(cx - 1, cy, grid, targetType, stack);
            CheckNeighbor(cx, cy + 1, grid, targetType, stack);
            CheckNeighbor(cx, cy - 1, grid, targetType, stack);
        }

        return connectedBlocks;
    }

    private void CheckNeighbor(int x, int y, Grid grid, BlockType targetType, Stack<Block> stack)
    {
        if (x >= 0 && x < grid.Width && y >= 0 && y < grid.Height)
        {
            Block neighbor = grid.Columns[x].Cells[y].Block;
            if (neighbor != null && neighbor.Type == targetType && !visited[x, y])
            {
                stack.Push(neighbor);
            }
        }
    }
}
