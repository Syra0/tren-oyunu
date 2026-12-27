using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Runs the game with Unity's time. For testing in the Unity editor only: while T is held, time runs faster
    /// and the train does not wait for an answer, it goes on empty. Players of the finished game cannot do this.
    /// Players can hold the space bar to go a little faster, but only while the train is on its way.
    /// </summary>
    public sealed class TrainController : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float kilometresPerSecond = 0.15f;
        [SerializeField, Min(0f), Tooltip("Time for boarding, after the answer.")] private float stopSeconds = 5f;
        [SerializeField, Min(0f), Tooltip("How long the route is shown at the start of an hour.")] private float routeSeconds = 6f;
        [SerializeField, Min(1f), Tooltip("How many times faster while T is held.")] private float fastForward = 20f;

        [SerializeField, Min(1f), Tooltip("How many times faster while the space bar is held on the way.")] private float hurry = 2f;

        private TrainGame _game;

        // Created on first use, so it does not matter which component wakes up first.
        public TrainGame Game => _game ??= new TrainGame(new System.Random(), kilometresPerSecond, stopSeconds, routeSeconds);
        public TrainJourney Journey => Game.Journey;

        /// <summary>While the menu is open the game stands still.</summary>
        public bool IsPaused { get; set; }

        /// <summary>True in the Unity editor, false in the finished game.</summary>
        public static bool CanFastForward => Application.isEditor;

        private void Start() => Game.Begin(); // By now all others listen to the events.

        private void Update()
        {
            if (IsPaused) return;
            Keyboard keyboard = Keyboard.current;
            float speed = 1f;
            if (keyboard != null && keyboard.spaceKey.isPressed && Game.Phase == TripPhase.Moving) speed = hurry;
            if (CanFastForward && keyboard != null && keyboard.tKey.isPressed)
            {
                speed = fastForward;
                Game.Skip();
            }

            Game.Advance(Time.deltaTime * speed);
        }
    }
}
