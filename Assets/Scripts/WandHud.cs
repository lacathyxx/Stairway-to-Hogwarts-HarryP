using UnityEngine;
using UnityEngine.UI;

// Draw both slots and the brief spell effect on the existing screen-space canvas.
[RequireComponent(typeof(CanvasRenderer))]
public class WandHud : Graphic
{
    public static readonly Color Magic = new Color(0.55f, 0.88f, 1f);
    static readonly Color Gold = new Color(1f, 0.81f, 0.44f);
    PlayerInteractor player;
    static readonly Color Inactive = new Color(0.64f, 0.59f, 0.49f);
    bool selected;

    public void Initialize(PlayerInteractor owner, Font font)
    {
        player = owner;
        raycastTarget = false;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;
        rectTransform.anchoredPosition = Vector2.zero;
        Label("1", font, new Vector2(-74, 38));
        Label("2", font, new Vector2(20, 38));
        Label("Hand", font, new Vector2(47, 66));
    }

    void Label(string value, Font font, Vector2 position)
    {
        var label = new GameObject(value, typeof(RectTransform)).AddComponent<Text>();
        label.transform.SetParent(transform, false);
        label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 0);
        label.rectTransform.anchoredPosition = position;
        label.font = font;
        label.fontSize = 20;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Gold;
        label.text = value;
        label.raycastTarget = false;
        label.rectTransform.sizeDelta = new Vector2(76, 28);
    }

    void LateUpdate()
    {
        if (selected || player.Equipped) SetVerticesDirty();
        selected = player.Equipped;
    }

    static void Slot(VertexHelper vh, Vector2 center, bool active)
    {
        Line(vh, center + Vector2.left * 42, center + Vector2.right * 42, 84, active ? Gold : Inactive);
        Color fill = active ? new Color(0.18f, 0.13f, 0.08f, 0.96f) : new Color(0.035f, 0.045f, 0.08f, 0.94f);
        Line(vh, center + Vector2.left * 39, center + Vector2.right * 39, 78, fill);
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (!player) return;
        Vector2 slot = new Vector2(-47, rectTransform.rect.yMin + 63);
        Slot(vh, slot, selected);
        Slot(vh, new Vector2(47, slot.y), !selected);
        Color trim = selected ? Gold : Inactive;
        Vector2 tilt = new Vector2(0.6f, 0.8f);
        Line(vh, slot - tilt * 25, slot - tilt * 9, 7, trim);
        Line(vh, slot - tilt * 9, slot + tilt * 23, 3, trim);
        Star(vh, slot + tilt * 24, 10, selected ? Magic : trim);

        WandView wand = player.Wand;
        if (!selected || !wand) return;
        float age = wand.CastAge;
        bool aimed = player.Stair && !player.Stair.IsTurning;
        Color ring = aimed ? Magic : new Color(0.75f, 0.86f, 1f, 0.45f);
        Circle(vh, Vector2.zero, 14 + 10 * Mathf.Clamp01(1 - age * 3), ring);
        Vector2 tip = Project(wand, wand.Tip);
        if (aimed || age < WandView.ImpactTime)
        {
            float pulse = 1f + 0.12f * Mathf.Sin(Time.time * 7);
            Glow(vh, tip, 36 * pulse, Magic);
            Star(vh, tip, 14 * pulse, Color.white);
        }
        if (age < 0.1f || age > 0.75f || wand.View.WorldToViewportPoint(wand.Impact).z <= 0) return;
        Vector2 end = Project(wand, wand.Impact);
        float flight = Mathf.Clamp01((age - 0.1f) / (WandView.ImpactTime - 0.1f));
        float burst = Mathf.Clamp01((age - WandView.ImpactTime) / 0.45f);
        Vector2 head = Vector2.Lerp(tip, end, flight);
        if (burst < 0.3f)
        {
            Vector2 tail = Vector2.Lerp(tip, end, burst / 0.3f);
            Line(vh, tail, head, 12, new Color(0.3f, 0.75f, 1f, 0.3f));
            Line(vh, tail, head, 3, Color.white);
        }
        Glow(vh, head, 48 * (1 - burst), Magic);
        if (burst <= 0) return;
        for (int i = 0; i < 15; i++)
        {
            Vector2 ray = new Vector2(Mathf.Sin(i * 2.4f), Mathf.Cos(i * 2.4f));
            Star(vh, end + ray * (30 + i * 6) * Mathf.Sqrt(burst), 11 * (1 - burst), i % 2 == 0 ? Magic : Color.white);
        }
    }

    Vector2 Project(WandView wand, Vector3 point)
    {
        Vector2 viewport = wand.View.WorldToViewportPoint(point);
        return Vector2.Scale(viewport - Vector2.one * 0.5f, rectTransform.rect.size);
    }

    static void Star(VertexHelper vh, Vector2 center, float size, Color tint)
    {
        Vector2 up = Vector2.up * size, side = Vector2.right * size * 0.7f;
        Line(vh, center - up, center + up, size * 0.22f, tint);
        Line(vh, center - side, center + side, size * 0.22f, tint);
    }

    static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color tint)
    {
        Vector2 offset = Vector2.Perpendicular(b - a).normalized * (width * 0.5f);
        int n = vh.currentVertCount;
        vh.AddVert(a - offset, tint, Vector2.zero);
        vh.AddVert(a + offset, tint, Vector2.zero);
        vh.AddVert(b + offset, tint, Vector2.zero);
        vh.AddVert(b - offset, tint, Vector2.zero);
        vh.AddTriangle(n, n + 1, n + 2);
        vh.AddTriangle(n, n + 2, n + 3);
    }

    static void Circle(VertexHelper vh, Vector2 center, float radius, Color tint)
    {
        Vector2 prev = center + Vector2.right * radius;
        for (int i = 1; i <= 32; i++)
        {
            float angle = i * Mathf.PI / 16;
            Vector2 p = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            Line(vh, prev, p, 2, tint);
            prev = p;
        }
    }

    static void Glow(VertexHelper vh, Vector2 center, float radius, Color tint)
    {
        int n = vh.currentVertCount;
        vh.AddVert(center, tint, Vector2.zero);
        for (int i = 0; i <= 24; i++)
        {
            float angle = i * Mathf.PI / 12;
            Vector2 p = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            vh.AddVert(p, Color.clear, Vector2.zero);
            if (i > 0) vh.AddTriangle(n, n + i + 1, n + i);
        }
    }
}
