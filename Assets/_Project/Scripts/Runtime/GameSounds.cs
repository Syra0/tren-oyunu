using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Plays a short sound when something happens in the game.</summary>
    public sealed class GameSounds : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private AudioSource station;
        [SerializeField] private AudioSource feedback;
        [SerializeField] private AudioClip chime;
        [SerializeField] private AudioClip horn;
        [SerializeField] private AudioClip coin;
        [SerializeField] private AudioClip right;
        [SerializeField] private AudioClip wrong;
        [SerializeField] private AudioClip buy;
        [SerializeField] private AudioClip rewind;
        [SerializeField] private AudioClip win;
        [SerializeField] private AudioClip dayOver;
        [SerializeField] private AudioClip lose;
        [SerializeField, Min(0f), Tooltip("The answer is heard after the chime of the station.")] private float answerDelay = 0.9f;

        private float _stationLoudness, _feedbackLoudness; // As set in the scene.
        private TripPhase _lastPhase;
        private int _lastPurchases;

        private void Awake()
        {
            _stationLoudness = station.volume;
            _feedbackLoudness = feedback.volume;
        }

        private void OnEnable()
        {
            controller.Game.Arrived += OnArrived;
            controller.Game.Departed += OnDeparted;
            controller.Game.RewindStarted += OnRewindStarted;
            _lastPurchases = Purchases;
        }

        private void OnDisable()
        {
            controller.Game.Arrived -= OnArrived;
            controller.Game.Departed -= OnDeparted;
            controller.Game.RewindStarted -= OnRewindStarted;
        }

        private int Purchases => controller.Game.Upgrades.Wagons + controller.Game.Upgrades.SpeedLevel;

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            if (_lastPhase != TripPhase.Boarding && game.Phase == TripPhase.Boarding && game.Passengers.RiderCount > 0)
                Play(feedback, coin);
            _lastPhase = game.Phase;

            int purchases = Purchases;
            if (purchases != _lastPurchases) Play(feedback, purchases > _lastPurchases ? buy : coin); // Fewer means undone.
            _lastPurchases = purchases;
        }

        private void OnDeparted() => Play(station, horn);
        private void OnRewindStarted(int price) => Play(feedback, rewind);

        private void OnArrived(TripResult result)
        {
            Play(station, chime);
            AudioClip answer = AnswerTo(result);
            if (answer != null) Play(feedback, answer, answerDelay);
        }

        /// <summary>Nothing when the train came without passengers and the game goes on.</summary>
        private AudioClip AnswerTo(TripResult result)
        {
            TrainGame game = controller.Game;
            if (game.Phase == TripPhase.Lost) return lose;
            if (game.Phase == TripPhase.DayOver) return game.Upgrades.IsComplete ? win : dayOver;
            if (result.Angry > 0) return wrong;
            return result.Happy > 0 ? right : null;
        }

        private void Play(AudioSource source, AudioClip clip, float delay = 0f)
        {
            source.volume = GameSettings.Effects * (source == station ? _stationLoudness : _feedbackLoudness);
            source.clip = clip;
            source.PlayDelayed(delay);
        }
    }
}
