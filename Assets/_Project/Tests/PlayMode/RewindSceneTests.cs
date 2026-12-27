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
    /// <summary>Plays a wrong answer in the real scene and takes it back.</summary>
    public sealed class RewindSceneTests
    {
        private TrainGame _game;

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            GameMenu.SkipNextMainMenu();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Scenes/World.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            _game = Object.FindAnyObjectByType<TrainController>().Game;
            Time.timeScale = 5f;
            yield return Until(() => _game.Phase == TripPhase.Choosing);
        }

        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        [UnityTest]
        public IEnumerator TakingAWrongAnswerBack_PutsEverybodyOnThePlatformAgain()
        {
            int people = Figures();
            Vector3 train = Object.FindAnyObjectByType<TrainView>().transform.position;
            _game.Wallet.Earn(100);
            Answer(false);
            yield return Until(() => _game.Journey.LegProgress > 0.03f);
            yield return null;
            Assert.That(GameObject.Find("Rewind").GetComponentInChildren<Button>().interactable, Is.True);
            Assert.That(Object.FindAnyObjectByType<TrainView>().transform.position, Is.Not.EqualTo(train));

            GameObject.Find("Rewind").GetComponentInChildren<Button>().onClick.Invoke();
            yield return null;
            Assert.That(Clip(), Is.EqualTo("Rewind"));
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            yield return null;
            yield return null;

            Assert.That(Figures(), Is.EqualTo(people));
            foreach (PassengerView view in Object.FindObjectsByType<PassengerView>(FindObjectsInactive.Exclude))
                Assert.That(view.GetComponentInParent<TrainView>(), Is.Null, "Nobody is left in the train.");
            Assert.That(Vector3.Distance(Object.FindAnyObjectByType<TrainView>().transform.position, train), Is.LessThan(0.01f));
            Assert.That(GameObject.Find("Rewind"), Is.Null);
            Assert.That(GameObject.Find("Choices"), Is.Not.Null);

            Answer(true); // The game goes on as always.
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            Assert.That(_game.Mistakes.InARow, Is.Zero);
        }

        [UnityTest]
        public IEnumerator WithoutMoney_TheButtonIsOffAndLaterThePanelIsGone()
        {
            Answer(false);
            yield return Until(() => _game.Phase == TripPhase.Moving);
            yield return null;
            Assert.That(GameObject.Find("Rewind").GetComponentInChildren<Button>().interactable, Is.False);
            yield return Until(() => _game.Journey.LegProgress > 0.5f);
            yield return null;
            Assert.That(GameObject.Find("Rewind"), Is.Null);
        }

        [UnityTest]
        public IEnumerator AfterARightAnswer_NothingIsOffered()
        {
            _game.Wallet.Earn(100);
            Answer(true);
            yield return Until(() => _game.Phase == TripPhase.Moving);
            yield return null;
            Assert.That(GameObject.Find("Rewind"), Is.Null);
        }

        [UnityTest]
        public IEnumerator TheClockPanel_SaysHowManyStopsItIsToMerkez()
        {
            Assert.That(Stops(), Is.EqualTo("Merkez istasyonundasın"));
            Answer(true);
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            yield return null;
            Assert.That(Stops(), Is.EqualTo("Merkez'e en az 1 durak"));
            Answer(true);
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            yield return null;
            Assert.That(Stops(), Is.EqualTo("Merkez'e en az 2 durak"));
        }

        private static string Stops() => GameObject.Find("Stops To Merkez").GetComponent<TMP_Text>().text;
        private static string Clip() => Object.FindAnyObjectByType<GameSounds>().GetComponents<AudioSource>()[1].clip.name;
        private static int Figures() => Object.FindObjectsByType<PassengerView>(FindObjectsInactive.Exclude).Length;

        private void Answer(bool right)
        {
            for (int i = 0; i < StopQuiz.OptionCount; i++)
                if (_game.Quiz.Option(i) == _game.Journey.NextStop == right)
                {
                    _game.Choose(i);
                    return;
                }
        }

        private static IEnumerator Until(System.Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 20f;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "It took too long.");
                yield return null;
            }
        }
    }
}
#endif
