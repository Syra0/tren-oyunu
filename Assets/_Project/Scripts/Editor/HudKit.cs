using TMPro;
using TrenOyunu.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.EditorTools
{
    /// <summary>The building blocks of the screen, all in the colours of the train and the station signs.</summary>
    public sealed class HudKit
    {
        public static readonly Color Navy = new Color(0.1f, 0.14f, 0.21f, 0.93f);
        public static readonly Color Ink = new Color(0.05f, 0.08f, 0.14f); // For text on light buttons.
        public static readonly Color Slate = new Color(0.24f, 0.3f, 0.4f);
        public static readonly Color Cream = new Color(0.97f, 0.95f, 0.89f);
        public static readonly Color Soft = new Color(0.72f, 0.77f, 0.84f);
        public static readonly Color Red = new Color(0.82f, 0.2f, 0.18f);
        public static readonly Color Amber = new Color(1f, 0.79f, 0.3f);
        public static readonly Color Green = new Color(0.55f, 0.85f, 0.56f);

        public static readonly Vector2 TopLeft = new Vector2(0f, 1f), TopRight = Vector2.one, Middle = new Vector2(0.5f, 0.5f);
        public static readonly Vector2 Top = new Vector2(0.5f, 1f), Bottom = new Vector2(0.5f, 0f), BottomLeft = Vector2.zero;

        public HudIcons Icons { get; } = new HudIcons();

        /// <summary>A layer of the screen. The one with the higher order is in front.</summary>
        public Canvas Canvas(string name, int order)
        {
            var canvas = new GameObject(name).AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        /// <summary>A dark sign with round corners, a red line like the one on the train, and a soft shadow.</summary>
        public RectTransform Panel(Transform parent, string name, Vector2 corner, Vector2 position, Vector2 size)
        {
            Image panel = Shape(parent, name, Icons.Rounded, corner, position, size, Navy);
            AddShadow(panel);
            Shape(panel.transform, "Red Line", Icons.Rounded, TopLeft, new Vector2(22f, -10f), new Vector2(size.x - 44f, 6f), Red, 8f);
            return panel.rectTransform;
        }

        /// <summary>A picture in one colour. A higher sharpness makes the round corners smaller.</summary>
        public Image Shape(Transform parent, string name, Sprite sprite, Vector2 corner, Vector2 position, Vector2 size, Color colour,
            float sharpness = 1f)
        {
            var image = new GameObject(name).AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier = sharpness;
            image.color = colour;
            image.raycastTarget = false;
            Pin(image.rectTransform, parent, corner, position, size);
            return image;
        }

        public Image Icon(Transform parent, Sprite sprite, Vector2 position, float size, Color colour) =>
            Shape(parent, sprite.name + " Icon", sprite, TopLeft, position, Vector2.one * size, colour);

        public TMP_Text Text(Transform parent, string name, Vector2 position, Vector2 size, float fontSize, Color colour,
            TextAlignmentOptions alignment = TextAlignmentOptions.Left, bool bold = false, string content = "")
        {
            var text = new GameObject(name).AddComponent<TextMeshProUGUI>();
            Pin(text.rectTransform, parent, TopLeft, position, size);
            text.fontSize = fontSize;
            text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            text.color = colour;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            text.text = content;
            return text;
        }

        public Button Button(Transform parent, string name, Vector2 position, Vector2 size, Color colour)
        {
            Image picture = Shape(parent, name, Icons.Rounded, TopLeft, position, size, Color.white); // The button colours it.
            picture.raycastTarget = true;
            AddShadow(picture);
            var button = picture.gameObject.AddComponent<Button>();
            ColorBlock colours = button.colors;
            colours.normalColor = colours.selectedColor = colour;
            colours.highlightedColor = Color.Lerp(colour, Amber, 0.45f);
            colours.pressedColor = Color.Lerp(colour, Color.black, 0.25f);
            colours.disabledColor = new Color(0.52f, 0.56f, 0.62f);
            button.colors = colours;
            button.navigation = new Navigation { mode = Navigation.Mode.None }; // Keys choose by number, not by arrows.
            return button;
        }

        /// <summary>A row of small lamps, see PipRow.</summary>
        public PipRow Lamps(Transform parent, string name, Vector2 position, int count, Color on)
        {
            var row = new GameObject(name, typeof(RectTransform)).AddComponent<PipRow>();
            Pin((RectTransform)row.transform, parent, TopLeft, position, new Vector2(count * 44f, 18f));
            var pips = new Image[count];
            for (int i = 0; i < count; i++)
                pips[i] = Shape(row.transform, "Lamp " + (i + 1), Icons.Rounded, TopLeft, new Vector2(i * 44f, 0f), new Vector2(38f, 18f), Slate, 3f);

            SceneBuilder.Set(row, "pips", property => SceneBuilder.SetArray(property, pips));
            SceneBuilder.Set(row, "on", property => property.colorValue = on);
            SceneBuilder.Set(row, "off", property => property.colorValue = Slate);
            return row;
        }

        public RectTransform Pin(RectTransform rect, Transform parent, Vector2 corner, Vector2 position, Vector2 size)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void AddShadow(Image image)
        {
            var shadow = image.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -5f);
        }
    }
}
