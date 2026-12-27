using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Records the last 10 seconds of a trip, 50 times a second, and plays them backwards.
    /// When a trip is longer, its beginning is overwritten and the train can no longer go back to the station.
    /// </summary>
    public sealed class TimeCompass
    {
        public const int Seconds = 10;
        private const int RecordsPerSecond = 50;
        private const float RecordSeconds = 1f / RecordsPerSecond;

        private readonly RingBuffer<JourneyMoment> _records = new RingBuffer<JourneyMoment>(Seconds * RecordsPerSecond);
        private float _time; // Not yet recorded or played.
        private bool _hasBeginning;

        /// <summary>How long the beginning of the trip is still remembered.</summary>
        public float SecondsLeft => _hasBeginning ? (_records.Capacity - _records.Count) * RecordSeconds : 0f;

        public void Start()
        {
            _records.Clear();
            _time = 0f;
            _hasBeginning = true;
        }

        public void Record(in JourneyMoment moment, float seconds)
        {
            for (_time += seconds; _time >= RecordSeconds; _time -= RecordSeconds)
            {
                if (_records.IsFull) _hasBeginning = false;
                _records.PushBack(moment);
            }
        }

        /// <summary>Goes back in time and gives the moment that is reached. False when nothing is left.</summary>
        public bool TryRewind(float seconds, out JourneyMoment moment)
        {
            moment = default;
            _time += seconds;
            do
            {
                if (!_records.TryPopBack(out moment)) return false;
                _time -= RecordSeconds;
            } while (_time >= RecordSeconds);

            return true;
        }
    }
}
