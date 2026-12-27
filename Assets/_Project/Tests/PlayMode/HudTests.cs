#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TMPro;
using TrenOyunu.Runtime;
using TrenOyunu.Simulation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace TrenOyunu.Tests
{
    /// <summary>Checks that the screen shows what is true in the game.</summary>
    public sealed class HudTests
    {
        private TrainGame _game;

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            GameMenu.SkipNextMainMenu();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Scenes/World.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            _game = Object.FindAnyObjectByType<TrainController>().Game;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Lamps_ShowWagonsAndSpeed()
        {
            Assert.That(Lit("Wagon Lamps"), Is.EqualTo(2));
            Assert.That(Lit("Speed Lamps"), Is.EqualTo(0));
            Assert.That(Lit("Mistake Lamps"), Is.EqualTo(0));

            _game.Wallet.Earn(1000);
            _game.Shop.TryBuyWagon();
            _game.Shop.TryBuySpeed();
            yield return null;
            Assert.That(Lit("Wagon Lamps"), Is.EqualTo(3));
            Assert.That(Lit("Speed Lamps"), Is.EqualTo(1));
        }

        [Test]
        public void TheRoute_IsDrawnFromLeftToRight()
        {
            TMP_Text[] names = Object.FindAnyObjectByType<RouteLine>().GetComponentsInChildren<TMP_Text>();
            int i = 0;
            float lastX = float.NegativeInfinity;
            for (var stop = _game.Journey.Route.Head; stop != null; stop = stop.Next, i++)
            {
                Assert.That(names[i].text, Is.EqualTo(StationNames.Of(stop.Value)));
                Assert.That(names[i].transform.position.x, Is.GreaterThan(lastX));
                lastX = names[i].transform.position.x;
            }

            Assert.That(names.Length, Is.EqualTo(i), "Only the stops of this route.");
        }

        [Test]
        public void EveryText_FitsIntoItsPlace()
        {
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>())
            foreach (TMP_Text text in canvas.GetComponentsInChildren<TMP_Text>(true))
                Assert.That(text.preferredWidth, Is.LessThanOrEqualTo(text.rectTransform.rect.width + 0.5f), text.name + ": " + text.text);
        }

        [UnityTest]
        public IEnumerator PassengerList_OpensOnTheWayAndSortsByAColumn()
        {
            Time.timeScale = 5f;
            var list = Object.FindAnyObjectByType<PassengerListHud>();
            while (_game.Phase != TripPhase.Choosing) yield return null;
            list.Toggle();
            yield return null;
            Assert.That(GameObject.Find("Passenger List"), Is.Null, "It would help with the question.");

            for (int i = 0; i < StopQuiz.OptionCount; i++)
                if (_game.Quiz.Option(i) == _game.Journey.NextStop) _game.Choose(i);
            yield return null;
            list.Toggle();
            yield return null;
            string[] names = Column("Name").Split('\n');
            Assert.That(names.Length, Is.EqualTo(Mathf.Min(_game.Passengers.RiderCount, PassengerListHud.RowsOnAPage)));

            GameObject.Find("Sort by Name").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.That(Column("Name"), Does.StartWith(_game.Log[0].Name));
            Assert.That(_game.Log.Column, Is.EqualTo(PassengerColumn.Name));

            while (_game.Phase != TripPhase.Choosing) yield return null;
            yield return null;
            Assert.That(GameObject.Find("Passenger List"), Is.Null);
        }

        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        private static string Column(string name) => GameObject.Find("Column " + name).GetComponent<TMP_Text>().text;
        private static int Lit(string row) => GameObject.Find(row).GetComponent<PipRow>().Lit;
    }
}
#endif
