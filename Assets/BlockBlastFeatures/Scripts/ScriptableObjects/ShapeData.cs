using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shape Data", menuName = "Scriptable Objects/Shape Data")]
public class ShapeData : ScriptableObject
{
    [Tooltip("List of coordinates representing the shape blocks relative to the center (0,0).")]
    public List<Vector2Int> columns = new List<Vector2Int>();
    
    // Optional: add rotation capability later, but Block Blast usually doesn't allow rotation.
}
