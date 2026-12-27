#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TrenOyunu.Runtime;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TrenOyunu.Tests
{
    /// <summary>Presses real keys and moves a real mouse, and watches where the camera goes.</summary>
    public sealed class CameraTests
    {
        private Transform _camera, _train;
        private Keyboard _keyboard;
        private Mouse _mouse;

        [UnitySetUp]
        public IEnumerator LoadWorld()
        {
            // A test has no window in front, so keys must also work without one.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            GameMenu.SkipNextMainMenu();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Scenes/World.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            _camera = Camera.main.transform;
            _train = Object.FindAnyObjectByType<TrainController>().transform;
            yield return null;
        }

        [TearDown]
        public void RemoveDevices()
        {
            InputSystem.RemoveDevice(_keyboard);
            InputSystem.RemoveDevice(_mouse);
        }

        [UnityTest]
        public IEnumerator Keys_TurnTheCameraAroundTheTrainButNotUpOrDown()
        {
            Vector3 before = _camera.position - _train.position;
            float heading = _camera.eulerAngles.y, tilt = _camera.eulerAngles.x;

            yield return Hold(Key.D, 0.6f);
            Vector3 after = _camera.position - _train.position;
            Assert.That(Mathf.DeltaAngle(heading, _camera.eulerAngles.y), Is.GreaterThan(15f), "D looks to the right.");
            Assert.That(after.y, Is.EqualTo(before.y).Within(0.05f));
            Assert.That(after.magnitude, Is.EqualTo(before.magnitude).Within(0.5f));
            Assert.That(_camera.eulerAngles.x, Is.EqualTo(tilt).Within(0.5f));

            yield return Hold(Key.LeftArrow, 1.4f);
            Assert.That(Mathf.DeltaAngle(heading, _camera.eulerAngles.y), Is.LessThan(-15f), "The left arrow looks to the left.");

            yield return Hold(Key.C, 0.1f);
            yield return new WaitForSeconds(1.5f);
            Assert.That(Mathf.DeltaAngle(heading, _camera.eulerAngles.y), Is.EqualTo(0f).Within(1f), "C goes back.");
        }

        [UnityTest]
        public IEnumerator DraggingWithTheMouse_TurnsTheCamera()
        {
            float heading = _camera.eulerAngles.y;
            var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            for (int i = 0; i < 10; i++) // Moving alone does nothing.
            {
                InputSystem.QueueStateEvent(_mouse, new MouseState { position = middle, delta = new Vector2(-10f, 0f) });
                yield return null;
            }

            Assert.That(Mathf.DeltaAngle(heading, _camera.eulerAngles.y), Is.EqualTo(0f).Within(0.5f));
            for (int i = 0; i < 20; i++)
            {
                var state = new MouseState { position = middle, delta = new Vector2(-Screen.width * 0.02f, 0f) };
                InputSystem.QueueStateEvent(_mouse, state.WithButton(MouseButton.Right));
                yield return null;
            }

            InputSystem.QueueStateEvent(_mouse, new MouseState { position = middle });
            yield return new WaitForSeconds(1f);
            Assert.That(Mathf.DeltaAngle(heading, _camera.eulerAngles.y), Is.GreaterThan(30f));
        }

        [UnityTest]
        public IEnumerator OnTheMap_TheCameraDoesNotTurn()
        {
            yield return Hold(Key.M, 0.1f);
            yield return new WaitForSeconds(2f);
            Quaternion before = _camera.rotation;
            yield return Hold(Key.D, 0.5f);
            Assert.That(Quaternion.Angle(before, _camera.rotation), Is.LessThan(0.5f));
        }

        [UnityTest]
        public IEnumerator TurningAllTheWayRoundInTheCity_NeverGoesIntoABuilding()
        {
            float heading = _camera.eulerAngles.y, turned = 0f;
            float deadline = Time.realtimeSinceStartup + 20f;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D));
            while (turned < 370f)
            {
                yield return null;
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                Assert.That(Physics.CheckSphere(_camera.position, 0.3f), Is.False, $"In a building after {turned:0} degrees.");
                turned += Mathf.DeltaAngle(heading, _camera.eulerAngles.y);
                heading = _camera.eulerAngles.y;
            }
        }

        private IEnumerator Hold(Key key, float seconds)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(key));
            yield return new WaitForSeconds(seconds);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return new WaitForSeconds(0.6f); // The camera comes to rest.
        }
    }
}
#endif
