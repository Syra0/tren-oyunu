using TMPro;
using TrenOyunu.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.EditorTools
{
    /// <summary>Builds the main menu with its settings page, in the same style as the rest of the screen.</summary>
    public static class MenuBuilder
    {
        private const float Width = 560f, Margin = 50f, Inside = Width - 2f * Margin;
        private const TextAlignmentOptions Centred = TextAlignmentOptions.Center;

        public static void Build(TrainController train, CameraRig camera, Canvas gameHud)
        {
            var kit = new HudKit();
            Canvas canvas = kit.Canvas("Menu", 10); // In front of the screen of the game.
            Image screen = kit.Shape(canvas.transform, "Menu Screen", null, HudKit.Middle, Vector2.zero, Vector2.zero, new Color(0.03f, 0.05f, 0.09f, 0.4f));
            screen.rectTransform.anchorMin = Vector2.zero;
            screen.rectTransform.anchorMax = Vector2.one;
            screen.raycastTarget = true; // Nothing behind the menu can be clicked.

            RectTransform panel = kit.Panel(screen.transform, "Menu Panel", new Vector2(0f, 0.5f), new Vector2(110f, 0f), new Vector2(Width, 780f));
            kit.Icon(panel, kit.Icons.Wagon, new Vector2(Width * 0.5f - 60f, -36f), 120f, HudKit.Red);
            kit.Text(panel, "Title", new Vector2(0f, -156f), new Vector2(Width, 84f), 66f, HudKit.Cream, Centred, true, "Tren Oyunu");
            TMP_Text subtitle = kit.Text(panel, "Subtitle", new Vector2(0f, -240f), new Vector2(Width, 40f), 25f, HudKit.Amber, Centred);

            RectTransform buttons = AddPage(kit, panel, "Buttons");
            Button play = AddButton(kit, buttons, "Play", HudKit.Red, Color.white, "Oyna", out TMP_Text playLabel);
            Button openSettings = AddButton(kit, buttons, "Open Settings", HudKit.Cream, HudKit.Ink, "Ayarlar", out _);
            Button mainMenu = AddButton(kit, buttons, "Main Menu", HudKit.Cream, HudKit.Ink, "Ana menüye dön", out _);
            Button quit = AddButton(kit, buttons, "Quit", HudKit.Cream, HudKit.Ink, "Çıkış", out _);
            var column = buttons.gameObject.AddComponent<VerticalLayoutGroup>(); // Closes the gap when a button is hidden.
            column.spacing = 20f;
            column.childControlWidth = column.childControlHeight = column.childForceExpandHeight = false;

            RectTransform settings = AddPage(kit, panel, "Settings");
            var hud = settings.gameObject.AddComponent<SettingsHud>();
            var percents = new TMP_Text[3];
            Link(hud, "master", AddSlider(kit, settings, "Master Volume", 0, "Genel ses", out percents[0]));
            Link(hud, "music", AddSlider(kit, settings, "Music Volume", 1, "Müzik", out percents[1]));
            Link(hud, "effects", AddSlider(kit, settings, "Effects Volume", 2, "Tren ve efektler", out percents[2]));
            SceneBuilder.Set(hud, "percents", property => SceneBuilder.SetArray(property, percents));
            Button fullScreen = kit.Button(settings, "Full Screen", new Vector2(0f, -276f), new Vector2(Inside, 68f), HudKit.Cream);
            Link(hud, "fullScreen", fullScreen);
            Link(hud, "fullScreenLabel", kit.Text(fullScreen.transform, "Label", Vector2.zero, new Vector2(Inside, 68f), 28f, HudKit.Ink, Centred, true));
            Button closeSettings = kit.Button(settings, "Close Settings", new Vector2(0f, -360f), new Vector2(Inside, 68f), HudKit.Red);
            kit.Text(closeSettings.transform, "Label", Vector2.zero, new Vector2(Inside, 68f), 28f, Color.white, Centred, true, "Geri");
            settings.gameObject.SetActive(false);

            var menu = canvas.gameObject.AddComponent<GameMenu>();
            Link(menu, "controller", train);
            Link(menu, "cameraRig", camera);
            Link(menu, "gameHud", gameHud);
            Link(menu, "screen", screen.gameObject);
            Link(menu, "buttons", buttons.gameObject);
            Link(menu, "settings", settings.gameObject);
            Link(menu, "subtitle", subtitle);
            Link(menu, "playLabel", playLabel);
            Link(menu, "play", play);
            Link(menu, "openSettings", openSettings);
            Link(menu, "closeSettings", closeSettings);
            Link(menu, "mainMenu", mainMenu);
            Link(menu, "quit", quit);
        }

        private static RectTransform AddPage(HudKit kit, Transform panel, string name)
        {
            var page = new GameObject(name, typeof(RectTransform));
            return kit.Pin((RectTransform)page.transform, panel, HudKit.TopLeft, new Vector2(Margin, -306f), new Vector2(Inside, 440f));
        }

        private static Button AddButton(HudKit kit, Transform page, string name, Color colour, Color textColour, string caption, out TMP_Text label)
        {
            var size = new Vector2(Inside, 86f);
            Button button = kit.Button(page, name, Vector2.zero, size, colour);
            label = kit.Text(button.transform, "Label", Vector2.zero, size, 34f, textColour, Centred, true, caption);
            return button;
        }

        /// <summary>A caption with a percentage and below it a rail with a red line and a round handle.</summary>
        private static Slider AddSlider(HudKit kit, Transform page, string name, int row, string caption, out TMP_Text percent)
        {
            float top = row * -90f;
            kit.Text(page, name + " Caption", new Vector2(0f, top), new Vector2(330f, 36f), 26f, HudKit.Cream, bold: true, content: caption);
            percent = kit.Text(page, name + " Percent", new Vector2(Inside - 120f, top), new Vector2(120f, 36f), 26f, HudKit.Amber, TextAlignmentOptions.Right, true);

            const float handleSize = 34f;
            var slider = new GameObject(name, typeof(RectTransform)).AddComponent<Slider>();
            var area = (RectTransform)slider.transform;
            kit.Pin(area, page, HudKit.TopLeft, new Vector2(0f, top - 38f), new Vector2(Inside, handleSize));
            kit.Shape(area, "Touch", null, HudKit.Middle, Vector2.zero, area.sizeDelta, Color.clear).raycastTarget = true; // Also a click beside the line counts.
            kit.Shape(area, "Rail", kit.Icons.Rounded, HudKit.Middle, Vector2.zero, new Vector2(Inside, 12f), HudKit.Slate, 4f);

            // The slider moves the right edge of the line and the handle between the ends of this part.
            var way = (RectTransform)new GameObject("Way", typeof(RectTransform)).transform;
            kit.Pin(way, area, HudKit.Middle, Vector2.zero, new Vector2(Inside - handleSize, 12f));
            Image fill = kit.Shape(way, "Fill", kit.Icons.Rounded, HudKit.Middle, Vector2.zero, new Vector2(handleSize, 0f), HudKit.Red, 4f);
            Image handle = kit.Shape(way, "Handle", kit.Icons.Dot, HudKit.Middle, Vector2.zero, new Vector2(handleSize, handleSize - 12f), Color.white);
            handle.raycastTarget = true;

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock colours = slider.colors;
            colours.normalColor = colours.selectedColor = HudKit.Cream;
            colours.highlightedColor = colours.pressedColor = HudKit.Amber;
            slider.colors = colours;
            slider.value = 1f;
            return slider;
        }

        private static void Link(Object target, string field, Object value) =>
            SceneBuilder.Set(target, field, property => property.objectReferenceValue = value);
    }
}
