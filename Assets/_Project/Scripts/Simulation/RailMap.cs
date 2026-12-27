using System;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Which stations are joined by track and how many kilometres apart they are.
    /// Kept as a distance table: Connect and DistanceBetween are O(1), memory is O(stations squared).
    /// </summary>
    public sealed class RailMap
    {
        public static readonly int StationCount = Enum.GetValues(typeof(Station)).Length;

        private readonly int[,] _kilometres = new int[StationCount, StationCount]; // 0 means no track.

        public void Connect(Station a, Station b, int kilometres)
        {
            if (kilometres < 1) throw new ArgumentOutOfRangeException(nameof(kilometres));
            _kilometres[(int)a, (int)b] = kilometres;
            _kilometres[(int)b, (int)a] = kilometres;
        }

        public bool AreConnected(Station a, Station b) => _kilometres[(int)a, (int)b] > 0;

        public int DistanceBetween(Station a, Station b)
        {
            int kilometres = _kilometres[(int)a, (int)b];
            if (kilometres == 0) throw new InvalidOperationException($"There is no track between {a} and {b}.");
            return kilometres;
        }

        /// <summary>The map of the game: 6 stations and 8 tracks.</summary>
        public static RailMap CreateDefault()
        {
            var map = new RailMap();
            map.Connect(Station.Merkez, Station.Orman, 3);
            map.Connect(Station.Merkez, Station.Dag, 7);
            map.Connect(Station.Orman, Station.Gol, 3);
            map.Connect(Station.Orman, Station.Liman, 4);
            map.Connect(Station.Dag, Station.Gol, 3);
            map.Connect(Station.Dag, Station.Sahil, 7);
            map.Connect(Station.Gol, Station.Sahil, 4);
            map.Connect(Station.Liman, Station.Sahil, 5);
            return map;
        }
    }
}
