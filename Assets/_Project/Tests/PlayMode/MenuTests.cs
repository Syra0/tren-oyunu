#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TMPro;
using TrenOyunu.Runtime;
using TrenOyunu.Simulation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace TrenOyunu.Tests
{
    /// <summary>Opens the game like a player does, with the main menu.</summary>
    public sealed class MenuTests
    {
        private Keyboard _keyboard;
        private TrainController _controller;
        private float _master, _music, _effects;

        private TrainGame Game => _controller.Game;

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _keyboard = InputSystem.AddDevice<Keyboard>();
            (_master, _music, _effects) = (GameSettings.Master, GameSettings.Music, GameSettings.Effects);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Scenes/World.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            _controller = Object.FindAnyObjectByType<TrainController>();
            yield return null;
        }

        [TearDown]
        public void PutEverythingBack()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(_keyboard);
            (GameSettings.Master, GameSettings.Music, GameSettings.Effects) = (_master, _music, _effects);
        }

        [UnityTest]
        public IEnumerator TheGame_WaitsBehindTheMainMenuUntilPlayIsClicked()
        {
            Time.timeScale = 10f;
            Assert.That(GameObject.Find("Menu Screen"), Is.Not.Null);
            Assert.That(GameObject.Find("Main Menu"), Is.Null, "We are already there.");
            Assert.That(GameObject.Find("Hud").GetComponent<Canvas>().enabled, Is.False);
            yield return new WaitForSeconds(10f);
            Assert.That(Game.Phase, Is.EqualTo(TripPhase.ShowingRoute));

            Click("Play");
            yield return null;
            Assert.That(GameObject.Find("Menu Screen"), Is.Null);
            Assert.That(GameObject.Find("Hud").GetComponent<Canvas>().enabled, Is.True);
            yield return new WaitForSeconds(7f);
            Assert.That(Game.Phase, Is.EqualTo(TripPhase.Choosing));
        }

        [UnityTest]
        public IEnumerator Esc_StopsTheTrainAndGoesOnAgain()
        {
            Click("Play");
            yield return StartTrain();
            yield return Press(Key.Escape);
            Assert.That(GameObject.Find("Menu Screen"), Is.Not.Null);
            Assert.That(GameObject.Find("Main Menu"), Is.Not.Null);
            Assert.That(GameObject.Find("Quit").transform.position.y, Is.LessThan(GameObject.Find("Main Menu").transform.position.y));
            float stoppedAt = Game.Journey.LegProgress;
            yield return Press(Key.L);
            yield return new WaitForSeconds(1f);
            Assert.That(Game.Journey.LegProgress, Is.EqualTo(stoppedAt));
            Assert.That(GameObject.Find("Passenger List"), Is.Null, "Keys of the game do nothing now.");

            yield return Press(Key.Escape);
            Assert.That(GameObject.Find("Menu Screen"), Is.Null);
            yield return new WaitForSeconds(0.5f);
            Assert.That(Game.Journey.LegProgress, Is.GreaterThan(stoppedAt));
        }

        [UnityTest]
        public IEnumerator WhilePaused_TheNumberKeysDoNotAnswer()
        {
            Click("Play");
            Time.timeScale = 10f;
            while (Game.Phase != TripPhase.Choosing) yield return null;
            yield return Press(Key.Escape);
            yield return Press(Key.Digit1);
            Assert.That(Game.Phase, Is.EqualTo(TripPhase.Choosing));
        }

        [UnityTest]
        public IEnumerator MainMenuButton_LeadsToANewGameBehindTheMainMenu()
        {
            Click("Play");
            yield return null;
            Game.Wallet.Earn(100);
            yield return Press(Key.Escape);
            Click("Main Menu");
            yield return null;
            yield return null;
            _controller = Object.FindAnyObjectByType<TrainController>();
            Assert.That(Game.Wallet.Money, Is.Zero);
            Assert.That(_controller.IsPaused, Is.True);
            Assert.That(GameObject.Find("Main Menu"), Is.Null);
        }

        [UnityTest]
        public IEnumerator Sliders_ChangeTheSoundAndAreRemembered()
        {
            Click("Open Settings");
            yield return null;
            Assert.That(GameObject.Find("Buttons"), Is.Null);
            Slide("Master Volume", 0.4f);
            Slide("Music Volume", 0f);
            Slide("Effects Volume", 0.25f);
            Assert.That(AudioListener.volume, Is.EqualTo(0.4f).Within(0.001f));
            Assert.That(PlayerPrefs.GetFloat("Sound.Effects"), Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(GameObject.Find("Effects Volume Percent").GetComponent<TMP_Text>().text, Is.EqualTo("%25"));
            yield return new WaitForSeconds(2.5f);
            Assert.That(GameObject.Find("Station Music").GetComponent<AudioSource>().volume, Is.Zero);

            Click("Close Settings");
            yield return null;
            Assert.That(GameObject.Find("Buttons"), Is.Not.Null);
            Click("Play");
            yield return StartTrain();
            Assert.That(Object.FindAnyObjectByType<GameSounds>().GetComponents<AudioSource>()[0].volume, Is.EqualTo(0.55f * 0.25f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator Space_MakesTheTrainFasterOnlyOnTheWay()
        {
            Click("Play");
            yield return Hold(Key.Space);
            float routeStart = Time.time;
            while (Game.Phase != TripPhase.Choosing) yield return null;
            Assert.That(Time.time - routeStart, Is.GreaterThan(5f), "The route is shown as long as always.");
            yield return new WaitForSeconds(0.5f);
            Assert.That(Game.Phase, Is.EqualTo(TripPhase.Choosing), "It does not answer the question.");

            yield return StartTrain();
            float fast = 0f, normal = 0f;
            yield return Measure(speed => fast = speed);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
            yield return null;
            yield return Measure(speed => normal = speed);
            Assert.That(fast / normal, Is.EqualTo(2f).Within(0.1f));
        }

        private IEnumerator Measure(System.Action<float> result)
        {
            float time = Time.time, place = Game.Journey.LegProgress;
            yield return new WaitForSeconds(1f);
            result((Game.Journey.LegProgress - place) / (Time.time - time));
        }

        private IEnumerator StartTrain()
        {
            while (Game.Phase != TripPhase.Choosing) yield return null;
            for (int i = 0; i < StopQuiz.OptionCount; i++)
                if (Game.Quiz.Option(i) == Game.Journey.NextStop) Game.Choose(i);
            while (Game.Phase != TripPhase.Moving) yield return null;
            yield return null;
        }

        private static void Click(string button) => GameObject.Find(button).GetComponent<Button>().onClick.Invoke();
        private static void Slide(string slider, float value) => GameObject.Find(slider).GetComponent<Slider>().value = value;

        private IEnumerator Hold(Key key)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(key));
            yield return null;
        }

        private IEnumerator Press(Key key)
        {
            yield return Hold(key);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }
    }
}
#endif
