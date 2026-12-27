using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Calm waiting music while the train stands at a station or the menu is open. It fades in and out, and at the next station
    /// it goes on where it stopped. It is quiet when the game is over, so the last tune can be heard.
    /// </summary>
    public sealed class StationMusic : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private AudioSource source;
        [SerializeField, Range(0f, 1f), Tooltip("When the music slider in the settings is at 100%. It starts at 50%.")] private float loudness = 0.2f;
        [SerializeField, Min(0.1f)] private float fadeSeconds = 2f;

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            bool isWaiting = controller.IsPaused || game.Phase != TripPhase.Moving && game.Phase != TripPhase.Lost && game.Phase != TripPhase.DayOver;
            source.volume = Mathf.MoveTowards(source.volume, isWaiting ? loudness * GameSettings.Music : 0f, loudness / fadeSeconds * Time.deltaTime);

            if (isWaiting && !source.isPlaying) source.Play(); // Goes on after a pause.
            else if (!isWaiting && source.isPlaying && source.volume <= 0f) source.Pause();
        }
    }
}
