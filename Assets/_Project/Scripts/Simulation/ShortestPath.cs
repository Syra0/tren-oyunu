using System;
using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// The shortest way between two stations, found with Dijkstra's algorithm. The fare is based on it.
    /// Every station looks at every other one, so a search is O(stations squared). It allocates nothing.
    /// </summary>
    public sealed class ShortestPath
    {
        private readonly RailMap _map;
        private readonly int[] _best = new int[RailMap.StationCount]; // Shortest distance found so far.
        private readonly MinHeap<Station> _toVisit = new MinHeap<Station>(32);

        public ShortestPath(RailMap map) => _map = map;

        public int Kilometres(Station from, Station to)
        {
            for (int i = 0; i < _best.Length; i++) _best[i] = int.MaxValue;
            _toVisit.Clear();
            _best[(int)from] = 0;
            _toVisit.Insert(from, 0);

            while (_toVisit.TryExtractMin(out Station nearest))
            {
                if (nearest == to) return _best[(int)to]; // Nothing left in the heap can be shorter.
                for (int i = 0; i < _best.Length; i++)
                {
                    var neighbour = (Station)i;
                    if (!_map.AreConnected(nearest, neighbour)) continue;

                    int distance = _best[(int)nearest] + _map.DistanceBetween(nearest, neighbour);
                    if (distance >= _best[i]) continue;
                    _best[i] = distance;
                    _toVisit.Insert(neighbour, distance);
                }
            }

            throw new InvalidOperationException($"There is no way from {from} to {to}.");
        }
    }
}
