using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// UI Image bileşenlerine 3-renkli yatay gradient ekleyen yardımcı component.
/// </summary>
[ExecuteInEditMode]
public class UIGradient : BaseMeshEffect
{
    public Color color1 = Color.white;
    public Color color2 = Color.white;
    public Color color3 = Color.white;
    public bool horizontal = true;

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        List<UIVertex> vertices = new List<UIVertex>();
        vh.GetUIVertexStream(vertices);

        if (vertices.Count == 0) return;

        float min = horizontal ? vertices[0].position.x : vertices[0].position.y;
        float max = horizontal ? vertices[0].position.x : vertices[0].position.y;

        for (int i = 1; i < vertices.Count; i++)
        {
            float pos = horizontal ? vertices[i].position.x : vertices[i].position.y;
            if (pos < min) min = pos;
            if (pos > max) max = pos;
        }

        float range = max - min;
        for (int i = 0; i < vertices.Count; i++)
        {
            UIVertex v = vertices[i];
            float pos = horizontal ? v.position.x : v.position.y;
            float t = (pos - min) / range;

            // 3-Color Lerp
            if (t <= 0.5f) v.color = Color.Lerp(color1, color2, t * 2f);
            else v.color = Color.Lerp(color2, color3, (t - 0.5f) * 2f);

            vertices[i] = v;
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(vertices);
    }
}
