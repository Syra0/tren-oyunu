using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Writes the announced stop on both outer sides of a passenger wagon, and a question mark until it is chosen.</summary>
    public sealed class DestinationSign : MonoBehaviour
    {
        [SerializeField] private TMP_Text[] boards;
        [SerializeField] private TrainController controller;

        private Station? _shown;
        private bool _isWritten;

        private void LateUpdate()
        {
            Station? stop = controller.Game.ShownStop;
            if (_isWritten && _shown == stop) return;

            _isWritten = true;
            _shown = stop;
            for (int i = 0; i < boards.Length; i++) boards[i].text = stop.HasValue ? StationNames.Of(stop.Value) : "?";
        }
    }
}
