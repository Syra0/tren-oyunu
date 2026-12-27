#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TrenOyunu.Runtime;
using TrenOyunu.Simulation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TrenOyunu.Tests
{
    /// <summary>Plays the real scene and checks which sound belongs to what happens.</summary>
    public sealed class SoundTests
    {
        private TrainGame _game;
        private float _music, _effects;
        private AudioSource _train, _station, _feedback;

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            (_music, _effects) = (GameSettings.Music, GameSettings.Effects); // Tested with the usual settings, whatever is set on this computer.
            (GameSettings.Music, GameSettings.Effects) = (0.5f, 1f);
            GameMenu.SkipNextMainMenu();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Scenes/World.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var controller = Object.FindAnyObjectByType<TrainController>();
            _game = controller.Game;
            _train = controller.GetComponent<AudioSource>();
            AudioSource[] sources = Object.FindAnyObjectByType<GameSounds>().GetComponents<AudioSource>();
            _station = sources[0];
            _feedback = sources[1];
            Time.timeScale = 10f;
            yield return null;
        }

        [TearDown]
        public void PutEverythingBack()
        {
            Time.timeScale = 1f;
            (GameSettings.Music, GameSettings.Effects) = (_music, _effects);
        }

        [UnityTest]
        public IEnumerator TheTrain_IsHeardOnTheWayAndQuietAtAStop()
        {
            Assert.That(_train.volume, Is.LessThan(0.01f));
            yield return Answer(true);
            yield return Until(() => _game.Journey.LegProgress > 0.4f);
            Assert.That(_train.loop && _train.isPlaying, Is.True);
            Assert.That(_train.volume, Is.GreaterThan(0.2f));

            yield return Until(() => _game.Phase == TripPhase.Choosing);
            yield return new WaitForSeconds(2f);
            Assert.That(_train.volume, Is.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator Music_PlaysAtStationsAndGoesOnAtTheNextOne()
        {
            AudioSource music = GameObject.Find("Station Music").GetComponent<AudioSource>();
            yield return new WaitForSeconds(4f);
            Assert.That(music.isPlaying && music.loop, Is.True);
            Assert.That(music.volume, Is.InRange(0.05f, 0.15f), "Only in the background.");

            yield return Answer(true);
            yield return Until(() => _game.Journey.LegProgress > 0.5f);
            Assert.That(music.isPlaying, Is.False, "On the way only the train is heard.");
            int stoppedAt = music.timeSamples;

            yield return Until(() => _game.Phase == TripPhase.Choosing);
            yield return new WaitForSeconds(4f);
            Assert.That(music.isPlaying, Is.True);
            Assert.That(music.volume, Is.InRange(0.05f, 0.15f), "Only in the background.");
            Assert.That(music.timeSamples, Is.GreaterThan(stoppedAt), "It goes on where it stopped.");
        }

        [UnityTest]
        public IEnumerator Music_IsQuietWhenTheGameIsLost()
        {
            for (int i = 0; i < MistakeRules.MistakesToLose; i++) yield return Answer(false);
            yield return Until(() => _game.Phase == TripPhase.Lost);
            yield return new WaitForSeconds(4f);
            Assert.That(GameObject.Find("Station Music").GetComponent<AudioSource>().isPlaying, Is.False);
        }

        [UnityTest]
        public IEnumerator ARightAnswer_SoundsLikeCoinsThenHornThenChimeAndPraise()
        {
            yield return Answer(true);
            yield return null;
            Assert.That(Name(_feedback), Is.EqualTo("Coin"));
            yield return Until(() => _game.Phase == TripPhase.Moving);
            Assert.That(Name(_station), Is.EqualTo("Horn"));
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            Assert.That(Name(_station), Is.EqualTo("Chime"));
            Assert.That(Name(_feedback), Is.EqualTo("Right"));
        }

        [UnityTest]
        public IEnumerator WrongAnswers_SoundWrongAndTheFourthSoundsLost()
        {
            for (int i = 1; i <= MistakeRules.MistakesToLose; i++)
            {
                yield return Answer(false);
                yield return Until(() => _game.Phase == TripPhase.Moving);
                yield return Until(() => _game.Phase != TripPhase.Moving);
                Assert.That(Name(_feedback), Is.EqualTo(i < MistakeRules.MistakesToLose ? "Wrong" : "Lose"));
            }
        }

        [UnityTest]
        public IEnumerator Buying_HasItsOwnSoundAndUndoGivesTheCoinsBack()
        {
            _game.Wallet.Earn(600);
            _game.Shop.TryBuyWagon();
            yield return null;
            Assert.That(Name(_feedback), Is.EqualTo("Buy"));
            _game.Shop.TryUndo();
            yield return null;
            Assert.That(Name(_feedback), Is.EqualTo("Coin"));
        }

        private static string Name(AudioSource source) => source.clip == null ? "" : source.clip.name;

        private IEnumerator Answer(bool right)
        {
            yield return Until(() => _game.Phase == TripPhase.Choosing);
            for (int i = 0; i < StopQuiz.OptionCount; i++)
                if (_game.Quiz.Option(i) == _game.Journey.NextStop == right)
                {
                    _game.Choose(i);
                    break;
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
