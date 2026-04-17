using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Block Type List", menuName = "Scriptable Objects/Variables/Block Type List")]
public class BlockTypeListVariable : ScriptableObject
{
#if UNITY_EDITOR
    [Multiline]
    public string DeveloperDescription = "";
#endif
    public List<BlockType> Items = new List<BlockType>();

    public void Add(BlockType item)
    {
        if (!Items.Contains(item))
            Items.Add(item);
    }

    public void Remove(BlockType item)
    {
        if (Items.Contains(item))
            Items.Remove(item);
    }
}
