using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Premium UI bileşenlerini (Gradient, Border, Shadow) runtime'da oluşturmak için yardımcı araçlar.
/// </summary>
public static class PremiumUIUtils
{
    public static void ApplyEmeraldGradient(Image img)
    {
        if (img == null) return;
        img.color = new Color(0.078f, 0.722f, 0.651f); // Teal-500 (#14B8A6)
    }

    public static GameObject CreateZapIcon(Transform parent, Color color)
    {
        GameObject zap = new GameObject("ZapIcon");
        zap.transform.SetParent(parent, false);
        TextMeshProUGUI txt = zap.AddComponent<TextMeshProUGUI>();
        txt.text = "⚡"; 
        txt.fontSize = 45;
        txt.color = color;
        txt.alignment = TextAlignmentOptions.Center;
        
        RectTransform rt = zap.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(60, 60);
        return zap;
    }

    public static void SetupBorder(GameObject target, float thickness, Color color, Sprite rounded)
    {
        GameObject border = new GameObject("Border");
        border.transform.SetParent(target.transform, false);
        border.transform.SetAsFirstSibling();
        
        Image img = border.AddComponent<Image>();
        img.sprite = rounded;
        img.type = Image.Type.Sliced;
        img.color = color;
        
        RectTransform rt = border.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(-thickness, -thickness);
        rt.offsetMax = new Vector2(thickness, thickness);
    }

    public static GameObject CreateBadge(Transform parent, string text, TMP_FontAsset font)
    {
        GameObject badge = new GameObject("Badge");
        badge.transform.SetParent(parent, false);
        Image img = badge.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.4f); // #00000066
        
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(badge.transform, false);
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = 20;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        
        RectTransform rt = badge.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1); rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-20, -20);
        rt.sizeDelta = new Vector2(120, 40);
        
        return badge;
    }

    public static GameObject CreateIcon(Transform parent, string symbol, float size, Color color)
    {
        GameObject icon = new GameObject("Icon_" + symbol);
        icon.transform.SetParent(parent, false);
        TextMeshProUGUI txt = icon.AddComponent<TextMeshProUGUI>();
        txt.text = symbol;
        txt.fontSize = size;
        txt.color = color;
        txt.alignment = TextAlignmentOptions.Center;
        
        RectTransform rt = icon.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(size * 1.5f, size * 1.5f);
        return icon;
    }
}
