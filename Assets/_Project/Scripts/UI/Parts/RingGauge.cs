using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class RingGauge : MaskableGraphic
{
    [Header("값")]
    [SerializeField, Range(0f, 1f)] private float fill = 1f;
    [SerializeField, Min(1)] private int segments = 1;

    [Header("형태 (픽셀)")]
    [SerializeField, Min(0f)] private float thickness = 8f;
    [SerializeField, Min(0f)] private float outline = 2.5f;
    [SerializeField, Min(0f)] private float dividerWidth = 2.5f;

    [Header("색상")]
    [SerializeField] private Color activeColor = new Color32(181, 230, 29, 255);
    [SerializeField] private Color inactiveColor = new Color32(127, 127, 127, 255);
    [SerializeField] private Color outlineColor = Color.black;
    [SerializeField] private Color centerColor = new Color(0f, 0f, 0f, 0.45f);

    private const int ArcSteps = 120;
    private const float Feather = 1f;

    public float Fill => fill;
    public int Segments => segments;

    public void SetValue(float newFill, int newSegments = 1)
    {
        newFill = Mathf.Clamp01(newFill);
        newSegments = Mathf.Max(1, newSegments);
        if (Mathf.Approximately(fill, newFill) && segments == newSegments) return;

        fill = newFill;
        segments = newSegments;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();
        Vector2 center = rect.center;
        float outer = Mathf.Min(rect.width, rect.height) * 0.5f - Feather;
        float ringOuter = outer - outline;
        float ringInner = ringOuter - thickness;
        float inner = ringInner - outline;
        if (inner <= Feather) return;

        AddArc(vh, center, 0f, inner, 0f, 1f, centerColor, centerColor);
        AddArc(vh, center, inner - Feather, inner, 0f, 1f, Transparent(outlineColor), outlineColor);
        AddArc(vh, center, inner, outer, 0f, 1f, outlineColor, outlineColor);
        AddArc(vh, center, outer, outer + Feather, 0f, 1f, outlineColor, Transparent(outlineColor));

        AddArc(vh, center, ringInner, ringOuter, 0f, fill, activeColor, activeColor);
        AddArc(vh, center, ringInner, ringOuter, fill, 1f, inactiveColor, inactiveColor);

        if (segments < 2) return;

        for (int i = 0; i < segments; i++)
            AddDivider(vh, center, ringInner, ringOuter, (float)i / segments);
    }

    private void AddArc(VertexHelper vh, Vector2 center, float innerRadius, float outerRadius,
        float from, float to, Color innerColor, Color outerColor)
    {
        if (to <= from) return;

        int steps = Mathf.Max(1, Mathf.CeilToInt((to - from) * ArcSteps));
        int start = vh.currentVertCount;
        Color32 innerTint = innerColor * color;
        Color32 outerTint = outerColor * color;

        for (int i = 0; i <= steps; i++)
        {
            Vector2 dir = Direction(Mathf.Lerp(from, to, (float)i / steps));
            vh.AddVert(center + dir * innerRadius, innerTint, Vector2.zero);
            vh.AddVert(center + dir * outerRadius, outerTint, Vector2.zero);

            if (i == 0) continue;
            int v = start + i * 2;
            vh.AddTriangle(v - 2, v - 1, v + 1);
            vh.AddTriangle(v - 2, v + 1, v);
        }
    }

    private void AddDivider(VertexHelper vh, Vector2 center, float innerRadius, float outerRadius, float turn)
    {
        Vector2 dir = Direction(turn);
        Vector2 side = new Vector2(dir.y, -dir.x) * (dividerWidth * 0.5f);
        Color32 tint = outlineColor * color;
        int v = vh.currentVertCount;

        vh.AddVert(center + dir * innerRadius - side, tint, Vector2.zero);
        vh.AddVert(center + dir * outerRadius - side, tint, Vector2.zero);
        vh.AddVert(center + dir * outerRadius + side, tint, Vector2.zero);
        vh.AddVert(center + dir * innerRadius + side, tint, Vector2.zero);
        vh.AddTriangle(v, v + 1, v + 2);
        vh.AddTriangle(v, v + 2, v + 3);
    }

    private static Vector2 Direction(float turn)
    {
        float angle = turn * Mathf.PI * 2f;
        return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
    }

    private static Color Transparent(Color c) => new Color(c.r, c.g, c.b, 0f);
}
