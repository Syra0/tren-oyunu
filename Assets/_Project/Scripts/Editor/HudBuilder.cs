using TMPro;
using TrenOyunu.Runtime;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TrenOyunu.EditorTools
{
    /// <summary>Builds everything on the screen: clock, money, message, keys, route, the four choices, the rewind, the passenger list, the shop and the end.</summary>
    public static class HudBuilder
    {
        private const TextAlignmentOptions Centred = TextAlignmentOptions.Center;

        public static Canvas Build(TrainController train)
        {
            var kit = new HudKit();
            Canvas canvas = kit.Canvas("Hud", 0);
            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
            AddJourney(kit, canvas, train);
            AddMoney(kit, canvas, train);
            AddChoices(kit, canvas, train);
            AddRewind(kit, canvas, train);
            AddPassengerList(kit, canvas, train);
            AddShop(kit, canvas, train);
            AddEnd(kit, canvas, train); // Last, so it lies over everything else.
            return canvas;
        }

        private static void AddJourney(HudKit kit, Canvas canvas, TrainController train)
        {
            RectTransform panel = kit.Panel(canvas.transform, "Journey", HudKit.TopLeft, new Vector2(30f, -30f), new Vector2(520f, 164f));
            TMP_Text clock = kit.Text(panel, "Clock", new Vector2(26f, -26f), new Vector2(200f, 84f), 66f, HudKit.Amber, bold: true);
            kit.Shape(panel, "Divider", null, HudKit.TopLeft, new Vector2(236f, -32f), new Vector2(2f, 76f), HudKit.Slate);
            kit.Text(panel, "Caption", new Vector2(258f, -28f), new Vector2(240f, 30f), 22f, HudKit.Soft, content: "Sonraki durak");
            TMP_Text stop = kit.Text(panel, "Next Stop", new Vector2(258f, -58f), new Vector2(240f, 54f), 42f, HudKit.Cream, bold: true);

            kit.Icon(panel, kit.Icons.Dot, new Vector2(30f, -127f), 16f, HudKit.Red);
            TMP_Text stops = kit.Text(panel, "Stops To Merkez", new Vector2(58f, -118f), new Vector2(430f, 34f), 24f, HudKit.Soft);

            AddKey(kit, canvas, 0, "M", "Harita");
            AddKey(kit, canvas, 1, "C", "Kamerayı düzelt");
            AddKey(kit, canvas, 2, "A  D", "Etrafa bak (ya da fareyle sürükle)");
            AddKey(kit, canvas, 3, "L", "Yolcu listesi (yalnızca yolda)");
            AddKey(kit, canvas, 4, "Boşluk", "Hızlan (yoldayken basılı tut)");
            AddKey(kit, canvas, 5, "Esc", "Menü");
            GameObject testHelp = AddKey(kit, canvas, 6, "T", "Hızlandır (yalnızca test)");

            var hud = canvas.gameObject.AddComponent<JourneyHud>();
            Link(hud, "controller", train);
            Link(hud, "clock", clock);
            Link(hud, "nextStop", stop);
            Link(hud, "stopsToMerkez", stops);
            Link(hud, "testHelp", testHelp);
        }

        /// <summary>One line of help in the lower left corner: a small key and what it does.</summary>
        private static GameObject AddKey(HudKit kit, Canvas canvas, int row, string key, string what)
        {
            var line = new GameObject("Key " + key, typeof(RectTransform));
            kit.Pin((RectTransform)line.transform, canvas.transform, HudKit.BottomLeft, new Vector2(30f, 24f + row * 42f), new Vector2(420f, 36f));
            Image cap = kit.Shape(line.transform, "Cap", kit.Icons.Rounded, HudKit.TopLeft, Vector2.zero, new Vector2(66f, 36f), HudKit.Cream, 2.4f);
            kit.Text(cap.transform, "Key", Vector2.zero, new Vector2(66f, 36f), key.Length > 4 ? 17f : 22f, HudKit.Ink, Centred, true, key);
            Image back = kit.Shape(line.transform, "Back", kit.Icons.Rounded, HudKit.TopLeft, new Vector2(72f, 0f), Vector2.zero, HudKit.Navy, 2.4f);
            TMP_Text text = kit.Text(back.transform, "What", new Vector2(14f, 0f), Vector2.zero, 20f, HudKit.Cream, content: what);
            float width = Mathf.Ceil(text.preferredWidth) + 1f;
            text.rectTransform.sizeDelta = new Vector2(width, 36f);
            back.rectTransform.sizeDelta = new Vector2(width + 28f, 36f);
            return line;
        }

        private static void AddMoney(HudKit kit, Canvas canvas, TrainController train)
        {
            RectTransform panel = kit.Panel(canvas.transform, "Money", HudKit.TopLeft, new Vector2(30f, -210f), new Vector2(400f, 270f));
            kit.Icon(panel, kit.Icons.Coin, new Vector2(26f, -32f), 46f, HudKit.Amber);
            TMP_Text money = kit.Text(panel, "Lira", new Vector2(86f, -28f), new Vector2(290f, 54f), 42f, HudKit.Amber, bold: true);

            AddRow(kit, panel, 0, kit.Icons.Person, "Yolcu");
            TMP_Text riders = kit.Text(panel, "Riders", new Vector2(196f, -92f), new Vector2(180f, 34f), 26f, HudKit.Cream, bold: true);
            AddRow(kit, panel, 1, kit.Icons.Wagon, "Vagon");
            PipRow wagons = kit.Lamps(panel, "Wagon Lamps", new Vector2(196f, -142f), TrainUpgrades.MostWagons, HudKit.Green);
            AddRow(kit, panel, 2, kit.Icons.Speed, "Hız");
            PipRow speed = kit.Lamps(panel, "Speed Lamps", new Vector2(196f, -184f), TrainUpgrades.MostSpeedLevel, HudKit.Green);
            AddRow(kit, panel, 3, kit.Icons.Warning, "Hata");
            PipRow mistakes = kit.Lamps(panel, "Mistake Lamps", new Vector2(196f, -226f), MistakeRules.MistakesToLose, HudKit.Red);

            RectTransform messagePanel = kit.Panel(canvas.transform, "Message", HudKit.Top, new Vector2(0f, -30f), new Vector2(760f, 84f));
            TMP_Text message = kit.Text(messagePanel, "Text", new Vector2(0f, -16f), new Vector2(760f, 62f), 27f, HudKit.Cream, Centred, true);

            var hud = canvas.gameObject.AddComponent<MoneyHud>();
            Link(hud, "controller", train);
            Link(hud, "money", money);
            Link(hud, "riders", riders);
            Link(hud, "wagons", wagons);
            Link(hud, "speed", speed);
            Link(hud, "mistakes", mistakes);
            Link(hud, "messagePanel", messagePanel.gameObject);
            Link(hud, "message", message);
        }

        private static void AddRow(HudKit kit, Transform panel, int row, Sprite icon, string caption)
        {
            float top = -92f - row * 42f;
            kit.Icon(panel, icon, new Vector2(32f, top), 34f, HudKit.Soft);
            kit.Text(panel, caption, new Vector2(86f, top), new Vector2(100f, 34f), 25f, HudKit.Soft, content: caption);
        }

        private static void AddChoices(HudKit kit, Canvas canvas, TrainController train)
        {
            var place = new Vector2(0f, 24f);
            var size = new Vector2(980f, 190f);
            RectTransform routePanel = kit.Panel(canvas.transform, "Route", HudKit.Bottom, place, size);
            kit.Text(routePanel, "Title", new Vector2(0f, -22f), new Vector2(size.x, 38f), 28f, HudKit.Cream, Centred, true, "Bu saatin rotası, aklında tut!");
            RouteLine route = AddRouteLine(kit, routePanel, size.x);
            kit.Text(routePanel, "Hint", new Vector2(0f, -152f), new Vector2(size.x, 28f), 20f, HudKit.Soft, Centred, content: "Tren sondan aynı yolla geri döner.");

            RectTransform choicePanel = kit.Panel(canvas.transform, "Choices", HudKit.Bottom, place, size);
            kit.Text(choicePanel, "Title", new Vector2(0f, -22f), new Vector2(size.x, 44f), 30f, HudKit.Cream, Centred, true, "Sıradaki durak hangisi?");
            var buttons = new Button[StopQuiz.OptionCount];
            var labels = new TMP_Text[StopQuiz.OptionCount];
            for (int i = 0; i < buttons.Length; i++)
            {
                // Looks like the sign of a station, with the number of its line.
                buttons[i] = kit.Button(choicePanel, "Choice " + (i + 1), new Vector2(26f + i * 235f, -78f), new Vector2(223f, 84f), HudKit.Cream);
                Image number = kit.Shape(buttons[i].transform, "Number", kit.Icons.Dot, HudKit.TopLeft, new Vector2(16f, -20f), Vector2.one * 44f, HudKit.Red);
                kit.Text(number.transform, "Text", Vector2.zero, Vector2.one * 44f, 27f, Color.white, Centred, true, (i + 1).ToString());
                labels[i] = kit.Text(buttons[i].transform, "Label", new Vector2(70f, 0f), new Vector2(145f, 84f), 32f, HudKit.Ink, bold: true);
            }

            var hud = canvas.gameObject.AddComponent<StopChoiceHud>();
            Link(hud, "controller", train);
            Link(hud, "routePanel", routePanel.gameObject);
            Link(hud, "route", route);
            Link(hud, "choicePanel", choicePanel.gameObject);
            SceneBuilder.Set(hud, "buttons", property => SceneBuilder.SetArray(property, buttons));
            SceneBuilder.Set(hud, "labels", property => SceneBuilder.SetArray(property, labels));
        }

        private static RouteLine AddRouteLine(HudKit kit, Transform panel, float width)
        {
            var route = new GameObject("Line").AddComponent<RouteLine>();
            var area = route.gameObject.AddComponent<RectTransform>();
            kit.Pin(area, panel, HudKit.TopLeft, new Vector2(130f, -66f), new Vector2(width - 260f, 80f));
            Image line = kit.Shape(area, "Rail", kit.Icons.Rounded, HudKit.TopLeft, new Vector2(0f, -10f), new Vector2(area.sizeDelta.x, 10f), HudKit.Red, 5f);

            var names = new TMP_Text[Timetable.MostStops];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = kit.Text(area, "Stop " + (i + 1), new Vector2(0f, -34f), new Vector2(220f, 44f), 34f, HudKit.Cream, Centred, true);
                names[i].rectTransform.pivot = HudKit.Top;
                Image dot = kit.Shape(names[i].transform, "Dot", kit.Icons.Dot, HudKit.Top, new Vector2(0f, 34f), Vector2.one * 30f, HudKit.Cream);
                kit.Shape(dot.transform, "Inside", kit.Icons.Dot, HudKit.Middle, Vector2.zero, Vector2.one * 16f, HudKit.Red);
            }

            Link(route, "line", line.rectTransform);
            SceneBuilder.Set(route, "names", property => SceneBuilder.SetArray(property, names));
            return route;
        }

        private static void AddRewind(HudKit kit, Canvas canvas, TrainController train)
        {
            const float width = 760f;
            RectTransform panel = kit.Panel(canvas.transform, "Rewind", HudKit.Bottom, new Vector2(0f, 24f), new Vector2(width, 170f));
            kit.Text(panel, "Title", new Vector2(0f, -22f), new Vector2(width, 40f), 28f, HudKit.Cream, Centred, true, "Yanlış durak! Zamanı geri sarabilirsin.");
            Button button = kit.Button(panel, "Rewind Button", new Vector2(130f, -74f), new Vector2(500f, 72f), HudKit.Amber);
            kit.Icon(button.transform, kit.Icons.Undo, new Vector2(22f, -16f), 40f, HudKit.Ink);
            TMP_Text label = kit.Text(button.transform, "Label", new Vector2(78f, 0f), new Vector2(410f, 72f), 27f, HudKit.Ink, bold: true);

            var hud = canvas.gameObject.AddComponent<RewindHud>();
            Link(hud, "controller", train);
            Link(hud, "panel", panel.gameObject);
            Link(hud, "button", button);
            Link(hud, "label", label);
        }

        private static void AddPassengerList(HudKit kit, Canvas canvas, TrainController train)
        {
            const float rowHeight = 36f, tableHeight = rowHeight * PassengerListHud.RowsOnAPage;
            RectTransform panel = kit.Panel(canvas.transform, "Passenger List", HudKit.TopRight, new Vector2(-30f, -30f), new Vector2(700f, 230f + tableHeight));
            kit.Text(panel, "Title", new Vector2(26f, -24f), new Vector2(300f, 42f), 32f, HudKit.Cream, bold: true, content: "Yolcu listesi");
            TMP_Text count = kit.Text(panel, "Count", new Vector2(400f, -24f), new Vector2(274f, 42f), 22f, HudKit.Soft, TextAlignmentOptions.Right);

            // In the order of the PassengerColumn enum.
            string[] names = { "Number", "Name", "Destination", "Fare", "State" };
            string[] captions = { "No", "Ad", "Durak", "Ücret", "Durum" };
            float[] widths = { 86f, 186f, 130f, 126f, 128f };
            var headers = new Button[names.Length];
            var columns = new TMP_Text[names.Length];
            float left = 20f;
            for (int i = 0; i < names.Length; i++)
            {
                headers[i] = kit.Button(panel, "Sort by " + names[i], new Vector2(left, -78f), new Vector2(widths[i] - 6f, 46f), HudKit.Cream);
                kit.Text(headers[i].transform, "Label", new Vector2(12f, 0f), new Vector2(widths[i] - 46f, 46f), 23f, HudKit.Ink, bold: true, content: captions[i]);
                columns[i] = kit.Text(panel, "Column " + names[i], new Vector2(left + 12f, -136f), new Vector2(widths[i] - 16f, tableHeight), 24f,
                    HudKit.Cream, TextAlignmentOptions.TopLeft);
                columns[i].lineSpacing = 35f; // Makes a line as high as a row.
                left += widths[i];
            }

            Image arrow = kit.Shape(headers[0].transform, "Arrow", kit.Icons.Triangle, new Vector2(1f, 0.5f), new Vector2(-20f, 0f), Vector2.one * 18f, HudKit.Red);
            arrow.rectTransform.pivot = HudKit.Middle;
            float bottom = -150f - tableHeight;
            Button newer = AddPageButton(kit, panel, "Previous Page", 20f, bottom, "Önceki");
            Button older = AddPageButton(kit, panel, "Next Page", 510f, bottom, "Sonraki");
            TMP_Text page = kit.Text(panel, "Page", new Vector2(190f, bottom), new Vector2(320f, 52f), 24f, HudKit.Soft, Centred);

            var hud = canvas.gameObject.AddComponent<PassengerListHud>();
            Link(hud, "controller", train);
            Link(hud, "panel", panel.gameObject);
            Link(hud, "count", count);
            Link(hud, "page", page);
            Link(hud, "previousPage", newer);
            Link(hud, "nextPage", older);
            Link(hud, "arrow", arrow.rectTransform);
            SceneBuilder.Set(hud, "headers", property => SceneBuilder.SetArray(property, headers));
            SceneBuilder.Set(hud, "columns", property => SceneBuilder.SetArray(property, columns));
        }

        private static Button AddPageButton(HudKit kit, Transform panel, string name, float left, float top, string caption)
        {
            Button button = kit.Button(panel, name, new Vector2(left, top), new Vector2(170f, 52f), HudKit.Soft);
            kit.Text(button.transform, "Label", Vector2.zero, new Vector2(170f, 52f), 24f, HudKit.Ink, Centred, true, caption);
            return button;
        }

        private static void AddShop(HudKit kit, Canvas canvas, TrainController train)
        {
            RectTransform panel = kit.Panel(canvas.transform, "Shop", HudKit.TopRight, new Vector2(-30f, -30f), new Vector2(420f, 306f));
            kit.Text(panel, "Title", new Vector2(26f, -24f), new Vector2(360f, 42f), 32f, HudKit.Cream, bold: true, content: "Dükkân");
            Button wagon = AddGoods(kit, panel, "Buy Wagon", -74f, kit.Icons.Wagon, "Yeni vagon", out TMP_Text wagonPrice);
            Button speed = AddGoods(kit, panel, "Buy Speed", -154f, kit.Icons.Speed, "Daha hızlı", out TMP_Text speedPrice);
            Button undo = kit.Button(panel, "Undo", new Vector2(20f, -234f), new Vector2(380f, 52f), HudKit.Soft);
            kit.Icon(undo.transform, kit.Icons.Undo, new Vector2(20f, -11f), 30f, HudKit.Ink);
            kit.Text(undo.transform, "Label", new Vector2(70f, 0f), new Vector2(300f, 52f), 24f, HudKit.Ink, bold: true, content: "Son alışı geri al");

            var hud = canvas.gameObject.AddComponent<ShopHud>();
            Link(hud, "controller", train);
            Link(hud, "panel", panel.gameObject);
            Link(hud, "wagonButton", wagon);
            Link(hud, "wagonPrice", wagonPrice);
            Link(hud, "speedButton", speed);
            Link(hud, "speedPrice", speedPrice);
            Link(hud, "undoButton", undo);
        }

        private static Button AddGoods(HudKit kit, Transform panel, string name, float top, Sprite icon, string caption, out TMP_Text price)
        {
            Button button = kit.Button(panel, name, new Vector2(20f, top), new Vector2(380f, 70f), HudKit.Cream);
            kit.Icon(button.transform, icon, new Vector2(16f, -15f), 40f, HudKit.Red);
            kit.Text(button.transform, "Label", new Vector2(70f, 0f), new Vector2(165f, 70f), 26f, HudKit.Ink, bold: true, content: caption);
            price = kit.Text(button.transform, "Price", new Vector2(240f, 0f), new Vector2(124f, 70f), 26f, HudKit.Ink, TextAlignmentOptions.Right, true);
            return button;
        }

        private static void AddEnd(HudKit kit, Canvas canvas, TrainController train)
        {
            // Covers the whole screen, so the game behind it becomes darker.
            Image cover = kit.Shape(canvas.transform, "End", null, HudKit.Middle, Vector2.zero, Vector2.zero, new Color(0.03f, 0.05f, 0.09f, 0.6f));
            cover.rectTransform.anchorMin = Vector2.zero;
            cover.rectTransform.anchorMax = Vector2.one;
            cover.raycastTarget = true;

            const float width = 720f;
            RectTransform panel = kit.Panel(cover.transform, "Card", HudKit.Middle, Vector2.zero, new Vector2(width, 570f));
            kit.Icon(panel, kit.Icons.Wagon, new Vector2(width * 0.5f - 48f, -30f), 96f, HudKit.Red);
            TMP_Text title = kit.Text(panel, "Title", new Vector2(0f, -122f), new Vector2(width, 80f), 62f, HudKit.Amber, Centred, true);
            TMP_Text summary = kit.Text(panel, "Summary", new Vector2(0f, -206f), new Vector2(width, 140f), 30f, HudKit.Cream, Centred);
            Button again = kit.Button(panel, "Play Again", new Vector2(width * 0.5f - 170f, -370f), new Vector2(340f, 78f), HudKit.Red);
            kit.Text(again.transform, "Label", Vector2.zero, new Vector2(340f, 78f), 32f, Color.white, Centred, true, "Yeniden başla");

            Button mainMenu = kit.Button(panel, "End Main Menu", new Vector2(width * 0.5f - 170f, -466f), new Vector2(340f, 64f), HudKit.Cream);
            kit.Text(mainMenu.transform, "Label", Vector2.zero, new Vector2(340f, 64f), 28f, HudKit.Ink, Centred, true, "Ana menü");

            var hud = canvas.gameObject.AddComponent<EndHud>();
            Link(hud, "controller", train);
            Link(hud, "panel", cover.gameObject);
            Link(hud, "title", title);
            Link(hud, "summary", summary);
            Link(hud, "again", again);
            Link(hud, "mainMenu", mainMenu);
        }

        private static void Link(Object target, string field, Object value) =>
            SceneBuilder.Set(target, field, property => property.objectReferenceValue = value);
    }
}
