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
    /// <summary>Plays the real scene at high speed, answers at every stop and watches the train and the passengers.</summary>
    public sealed class WorldSceneTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/World.unity";

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            GameMenu.SkipNextMainMenu();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            Time.timeScale = 40f;
        }

        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        [UnityTest]
        public IEnumerator InFourHours_TheTrainStopsAtEveryStationAndTheSignsAreRight()
        {
            TrainGame game = Object.FindAnyObjectByType<TrainController>().Game;
            TrainJourney journey = game.Journey;
            int answers = 0, happy = 0, angry = 0;
            game.Arrived += result => { happy += result.Happy; angry += result.Angry; };
            Transform[] vehicles =
            {
                GameObject.Find("Front Cab").transform, GameObject.Find("Wagon 1").transform,
                GameObject.Find("Wagon 2").transform, GameObject.Find("Rear Cab").transform
            };
            DestinationSign[] signs = Object.FindObjectsByType<DestinationSign>();
            var headlights = new Light[2];
            headlights[0] = vehicles[0].GetComponentInChildren<Light>();
            headlights[1] = vehicles[3].GetComponentInChildren<Light>();
            Light wagonLight = vehicles[1].GetComponentInChildren<Light>();
            Light sun = GameObject.Find("Sun").GetComponent<Light>();
            foreach (Renderer part in GameObject.Find("Train").GetComponentsInChildren<Renderer>())
                if (part.sharedMaterial.name == "Train Window")
                    Assert.That(part.sharedMaterial.IsKeywordEnabled("_EMISSION"), Is.True, "Windows cannot glow.");
            float darkSun = -1f, daySun = -1f;
            StationView[] stations = Object.FindObjectsByType<StationView>();
            var visited = new bool[stations.Length];
            float deadline = Time.realtimeSinceStartup + 60f;

            Assert.That(signs.Length, Is.EqualTo(2));
            while (journey.Hour < 12)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "The train is too slow or stuck.");
                foreach (Transform vehicle in vehicles) // The train climbs and turns, but never leans over.
                    Assert.That(Mathf.Abs(vehicle.forward.y), Is.LessThan(0.001f), vehicle.name);

                if (game.Phase == TripPhase.Choosing) Answer(game, ++answers % 4 != 0); // Every fourth answer is wrong.
                bool wasStopped = journey.IsStopped;
                Station? shown = game.ShownStop;
                TripPhase phase = game.Phase;
                bool wasDark = DayCycle.IsDark(journey.Hour, journey.Minute), wasReturning = journey.IsReturning;
                yield return null;
                Assert.That(wagonLight.enabled, Is.EqualTo(wasDark));
                Assert.That(headlights[0].enabled, Is.EqualTo(wasDark && !wasReturning));
                Assert.That(headlights[1].enabled, Is.EqualTo(wasDark && wasReturning));
                if (darkSun < 0f) darkSun = sun.intensity; // The game starts at 08:00, just before sunrise.
                daySun = sun.intensity;

                if (phase == TripPhase.Moving && game.Phase == TripPhase.Moving)
                    Assert.That(SittingPeople(vehicles), Is.EqualTo(game.Passengers.RiderCount));
                if (game.ShownStop == shown)
                    foreach (DestinationSign sign in signs)
                        foreach (TMP_Text board in sign.GetComponentsInChildren<TMP_Text>())
                            Assert.That(board.text, Is.EqualTo(shown.HasValue ? StationNames.Of(shown.Value) : "?"));

                // The view is drawn at the end of a frame, so look only when the train also stood still before.
                if (!wasStopped || !journey.IsStopped) continue;

                visited[(int)journey.Current] = true;
                foreach (StationView station in stations)
                    if (station.Station == journey.Current)
                        Assert.That(Vector3.Distance((vehicles[1].position + vehicles[2].position) * 0.5f, station.transform.position), Is.LessThan(0.01f));
            }

            Assert.That(visited, Is.All.True);
            Assert.That(happy, Is.GreaterThan(100));
            Assert.That(angry, Is.GreaterThan(5));
            Assert.That(game.Wallet.Money, Is.GreaterThan(500));
            Assert.That(daySun, Is.GreaterThan(darkSun * 2f));
        }

        [UnityTest]
        public IEnumerator ShopButtons_AddAWagonAndTakeItBack()
        {
            TrainGame game = Object.FindAnyObjectByType<TrainController>().Game;
            yield return null;
            Button buy = GameObject.Find("Buy Wagon").GetComponent<Button>(), undo = GameObject.Find("Undo").GetComponent<Button>();
            Assert.That(buy.interactable, Is.False, "There is no money yet.");

            game.Wallet.Earn(600);
            yield return null;
            Assert.That(buy.interactable, Is.True);
            buy.onClick.Invoke();
            yield return null;
            Assert.That(Object.FindObjectsByType<DestinationSign>().Length, Is.EqualTo(3));

            undo.onClick.Invoke();
            yield return null;
            Assert.That(Object.FindObjectsByType<DestinationSign>().Length, Is.EqualTo(2));
            Assert.That(game.Wallet.Money, Is.EqualTo(600));
        }

        [UnityTest]
        public IEnumerator FourMistakesInARow_LoseTheGameAndTheButtonStartsANewOne()
        {
            TrainGame game = Object.FindAnyObjectByType<TrainController>().Game;
            float deadline = Time.realtimeSinceStartup + 30f;
            while (game.Phase != TripPhase.Lost)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                if (game.Phase == TripPhase.Choosing) Answer(game, false);
                yield return null;
            }

            yield return null;
            GameObject.Find("Play Again").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            TrainGame newGame = Object.FindAnyObjectByType<TrainController>().Game;
            Assert.That(newGame, Is.Not.SameAs(game));
            Assert.That(newGame.Mistakes.InARow, Is.Zero);
            Assert.That(GameObject.Find("End"), Is.Null, "The end screen should be gone.");
        }

        private static void Answer(TrainGame game, bool right)
        {
            for (int i = 0; i < StopQuiz.OptionCount; i++)
            {
                if (game.Quiz.Option(i) == game.Journey.NextStop != right) continue;
                game.Choose(i);
                return;
            }
        }

        private static int SittingPeople(Transform[] vehicles)
        {
            int count = 0;
            foreach (Transform vehicle in vehicles) count += vehicle.GetComponentsInChildren<PassengerView>().Length;
            return count;
        }
    }
}
#endif
