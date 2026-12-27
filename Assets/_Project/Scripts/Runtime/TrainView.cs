using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Puts the cabs and the wagons on the track, one behind the other. The middle of the train is where
    /// the journey says it is, and this object moves there too, so the camera can follow it.
    /// There is a cab at each end, so the train never turns around: on the way back the other cab leads.
    /// </summary>
    public sealed class TrainView : MonoBehaviour
    {
        private static readonly Quaternion QuarterTurn = Quaternion.Euler(0f, -90f, 0f);

        [SerializeField] private TrainController controller;
        [SerializeField] private RailNetwork network;
        [SerializeField] private Transform frontCab;
        [SerializeField, Tooltip("All wagons the train can have, from east to west. Only the bought ones are shown.")] private Transform[] wagons;
        [SerializeField] private Transform rearCab;
        [SerializeField, Min(0.1f)] private float spacing = 4.5f;
        [SerializeField, Range(0.01f, 0.5f), Tooltip("Part of the trip spent speeding up, and again slowing down.")]
        private float ramp = 0.15f;

        private int _shownWagons = -1;

        private void Start() => ShowWagons();

        private void LateUpdate()
        {
            ShowWagons();
            TrainJourney journey = controller.Journey;
            RailTrack track = network.Find(journey.Current, journey.NextStop, out bool eastbound).Track;
            float progress = SpeedProfile.Ease(journey.LegProgress, ramp);
            float middle = (eastbound ? progress : 1f - progress) * track.Length;
            float front = middle + (_shownWagons + 1) * spacing * 0.5f;

            track.Evaluate(middle, out Vector3 centre, out _);
            transform.position = centre;
            Place(frontCab, track, front);
            for (int i = 0; i < _shownWagons; i++) Place(wagons[i], track, front - (i + 1) * spacing);
            Place(rearCab, track, front - (_shownWagons + 1) * spacing);
        }

        private static void Place(Transform vehicle, RailTrack track, float distance)
        {
            track.Evaluate(distance, out Vector3 position, out Vector3 direction);
            // The models point along +X and LookRotation turns +Z, so a quarter turn is added.
            vehicle.SetPositionAndRotation(position, Quaternion.LookRotation(direction) * QuarterTurn);
        }

        private void ShowWagons()
        {
            int count = controller.Game.Upgrades.Wagons;
            if (count == _shownWagons) return;

            _shownWagons = count;
            for (int i = 0; i < wagons.Length; i++) wagons[i].gameObject.SetActive(i < count);
        }
    }
}
