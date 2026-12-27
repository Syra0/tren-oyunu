using System;
using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Where the train is. It waits at a station, runs to the next one, turns back at Sahil,
    /// and starts the next hour's route when it is back at Merkez. One round trip is one game hour.
    /// Advance does constant work per station passed and allocates nothing.
    /// </summary>
    public sealed class TrainJourney
    {
        private readonly Timetable _timetable;
        private readonly RailMap _map;
        private readonly float _stopSeconds;
        private readonly bool _holdsAtStops;

        private DoublyLinkedList<Station> _route;
        private DLNode<Station> _stop;
        private int _routeKilometres;
        private int _finishedKilometres; // Finished legs of this round trip.
        private float _legKilometres;    // Distance covered on the current leg.
        private float _stopSecondsLeft;

        public TrainJourney(Timetable timetable, RailMap map, float kilometresPerSecond, float stopSeconds, int startHour = 8,
            bool holdsAtStops = false)
        {
            if (kilometresPerSecond <= 0f) throw new ArgumentOutOfRangeException(nameof(kilometresPerSecond));
            if (stopSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(stopSeconds));

            _timetable = timetable;
            _map = map;
            KilometresPerSecond = kilometresPerSecond;
            _stopSeconds = stopSeconds;
            _holdsAtStops = holdsAtStops;
            StartHour(startHour);
            StopTrain();
        }

        public float KilometresPerSecond { get; set; }
        public int Hour { get; private set; }
        public int Minute => (int)(60f * (_finishedKilometres + _legKilometres) / (2 * _routeKilometres));
        public bool IsStopped { get; private set; }

        /// <summary>True while the train waits for Release. The stop time starts after that.</summary>
        public bool IsHeld { get; private set; }

        public bool IsReturning { get; private set; }
        public Station Current => _stop.Value;
        public Station NextStop => _stop.Next.Value;
        public DoublyLinkedList<Station> Route => _route;

        /// <summary>Where the train goes from the next stop. It looks past the turns at Sahil and at Merkez.</summary>
        public Station StopAfterNext
        {
            get
            {
                if (_stop.Next.Next != null) return _stop.Next.Next.Value;
                return IsReturning ? _timetable.RouteAt(NextHour).Head.Next.Value : Current;
            }
        }

        public float LegProgress => _legKilometres / LegLength;

        private int NextHour => (Hour + 1) % 24;
        private int LegLength => _map.DistanceBetween(Current, NextStop);

        public JourneyMoment Moment => new JourneyMoment(_legKilometres, _stopSecondsLeft, IsStopped);

        public void Release() => IsHeld = false;

        /// <summary>Puts the train where it was earlier on this leg.</summary>
        internal void GoBackTo(in JourneyMoment moment)
        {
            _legKilometres = moment.LegKilometres;
            _stopSecondsLeft = moment.StopSecondsLeft;
            IsStopped = moment.IsStopped;
        }

        /// <summary>The train waits at the station again, as if it had never been released.</summary>
        internal void GoBackToStation()
        {
            _legKilometres = 0f;
            StopTrain();
        }

        public void Advance(float seconds)
        {
            while (seconds > 0f)
            {
                if (IsHeld) return;
                if (IsStopped)
                {
                    float wait = Math.Min(seconds, _stopSecondsLeft);
                    _stopSecondsLeft -= wait;
                    seconds -= wait;
                    if (_stopSecondsLeft <= 0f) IsStopped = false;
                    continue;
                }

                float secondsToStation = (LegLength - _legKilometres) / KilometresPerSecond;
                if (seconds < secondsToStation)
                {
                    _legKilometres += seconds * KilometresPerSecond;
                    return;
                }

                seconds -= secondsToStation;
                Arrive();
            }
        }

        private void Arrive()
        {
            _finishedKilometres += LegLength;
            _legKilometres = 0f;
            _stop = _stop.Next;
            if (_stop.Next == null) TurnAround();
            StopTrain();
        }

        private void TurnAround()
        {
            // Reversing twice also puts the timetable's route back in its original order.
            _route.Reverse();
            _stop = _route.Head;
            IsReturning = !IsReturning;
            if (!IsReturning) StartHour(NextHour);
        }

        private void StartHour(int hour)
        {
            Hour = hour;
            _route = _timetable.RouteAt(hour);
            _stop = _route.Head;
            _finishedKilometres = 0;
            _routeKilometres = 0;
            for (var stop = _stop; stop.Next != null; stop = stop.Next)
                _routeKilometres += _map.DistanceBetween(stop.Value, stop.Next.Value);
        }

        private void StopTrain()
        {
            IsStopped = true;
            IsHeld = _holdsAtStops;
            _stopSecondsLeft = _stopSeconds;
        }
    }
}
