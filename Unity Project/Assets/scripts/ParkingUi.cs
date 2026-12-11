using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class ParkingUi
{
    public static readonly Color Ink = new Color32(9, 19, 24, 255);
    public static readonly Color Panel = new Color32(17, 31, 38, 245);
    public static readonly Color Line = new Color32(36, 57, 65, 255);
    public static readonly Color TextColor = new Color32(244, 246, 233, 255);
    public static readonly Color Muted = new Color32(158, 181, 183, 255);
    public static readonly Color Mint = new Color32(155, 244, 202, 255);
    public static readonly Color Amber = new Color32(255, 190, 101, 255);
    public static readonly Color Danger = new Color32(255, 142, 123, 255);
    public static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    public static readonly Vector2 TopRight = Vector2.one;
    public static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    public static RectTransform CreateCanvas(Transform parent)
    {
        var root = new GameObject("Interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(parent, false);
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (EventSystem.current == null)
        {
            var input = new GameObject("UI Input", typeof(EventSystem), typeof(StandaloneInputModule));
            input.GetComponent<EventSystem>().sendNavigationEvents = false;
            input.transform.SetParent(parent, false);
        }
        return (RectTransform)root.transform;
    }

    public static RectTransform Region(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return rect;
    }

    public static RectTransform Place(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h)
    {
        return Region(parent, name, anchor, anchor, new Vector2(x, y), new Vector2(x + w, y + h));
    }

    public static RectTransform Fill(Transform parent, string name)
    {
        return Region(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    public static Image Paint(RectTransform rect, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Text Label(RectTransform rect, string value, int size, Color color,
        bool bold = false, TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        Text label = rect.gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        label.color = color;
        label.alignment = alignment;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }

    public static Text Action(RectTransform rect, string value, UnityAction clicked, bool primary = false)
    {
        Image backdrop = Paint(rect, Color.white);
        backdrop.raycastTarget = true;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = backdrop;
        ColorBlock colors = button.colors;
        colors.normalColor = primary ? Mint : Line;
        colors.highlightedColor = primary ? new Color32(201, 255, 223, 255) : new Color32(57, 83, 90, 255);
        colors.pressedColor = primary ? new Color32(114, 212, 167, 255) : Panel;
        colors.selectedColor = colors.normalColor;
        colors.disabledColor = Panel;
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(clicked);
        return Label(Fill(rect, "Label"), value, 16, primary ? Ink : TextColor, true, TextAnchor.MiddleCenter);
    }
}
