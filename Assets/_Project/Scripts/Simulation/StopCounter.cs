using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// How many stops it is from one station to another, over the fewest stops. Breadth-first search: first all
    /// neighbours, then their neighbours, and so on. Kilometres do not count here, unlike in ShortestPath.
    /// O(stations squared). It allocates nothing.
    /// </summary>
    public sealed class StopCounter
    {
        private const int NotSeen = -1;

        private readonly RailMap _map;
        private readonly int[] _stops = new int[RailMap.StationCount];
        private readonly RingQueue<Station> _toVisit = new RingQueue<Station>(RailMap.StationCount);

        public StopCounter(RailMap map) => _map = map;

        /// <summary>Returns -1 when there is no way.</summary>
        public int Count(Station from, Station to)
        {
            for (int i = 0; i < _stops.Length; i++) _stops[i] = NotSeen;
            _toVisit.Clear();
            _stops[(int)from] = 0;
            _toVisit.Enqueue(from);

            while (_stops[(int)to] == NotSeen && _toVisit.TryDequeue(out Station here))
                for (int i = 0; i < _stops.Length; i++)
                {
                    if (_stops[i] != NotSeen || !_map.AreConnected(here, (Station)i)) continue;
                    _stops[i] = _stops[(int)here] + 1;
                    _toVisit.Enqueue((Station)i);
                }

            return _stops[(int)to];
        }
    }
}
