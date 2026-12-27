using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>A track in the scene. It runs from its west station to its east station.</summary>
    public sealed class TrackView : MonoBehaviour
    {
        /// <summary>How far the track stays straight on each side of a station.</summary>
        public const float StationStraight = 14f;

        [SerializeField] private StationView west;
        [SerializeField] private StationView east;

        private RailTrack _track;

        public StationView West => west;
        public StationView East => east;
        public RailTrack Track =>
            _track ??= new RailTrack(west.transform.position, east.transform.position, StationStraight);
    }
}
