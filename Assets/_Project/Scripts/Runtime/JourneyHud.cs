using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Shows the game clock, the next stop and how far Merkez is. Texts change only when their value does.</summary>
    public sealed class JourneyHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private TMP_Text clock;
        [SerializeField] private TMP_Text nextStop;
        [SerializeField] private TMP_Text stopsToMerkez;
        [SerializeField, Tooltip("The help for the T key, which players do not have.")] private GameObject testHelp;

        private int _shownTime = -1;
        private Station? _shownStop, _shownPlace;
        private bool _isWritten;

        private void Start() => testHelp.SetActive(TrainController.CanFastForward);

        private void LateUpdate()
        {
            TrainJourney journey = controller.Journey;

            int time = journey.Hour * 60 + journey.Minute;
            if (time != _shownTime)
            {
                _shownTime = time;
                clock.SetText("{0:00}:{1:00}", (float)journey.Hour, (float)journey.Minute);
            }

            if (_shownPlace != journey.Current)
            {
                _shownPlace = journey.Current;
                int stops = controller.Game.StopCounter.Count(journey.Current, Station.Merkez);
                stopsToMerkez.text = stops == 0 ? "Merkez istasyonundasın" : $"Merkez'e en az {stops} durak";
            }

            Station? stop = controller.Game.ShownStop;
            if (!_isWritten || _shownStop != stop)
            {
                _isWritten = true;
                _shownStop = stop;
                nextStop.text = stop.HasValue ? StationNames.Of(stop.Value) : "?";
            }
        }
    }
}
