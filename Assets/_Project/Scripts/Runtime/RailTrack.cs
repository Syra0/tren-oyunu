using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// The line a train follows between two stations. It leaves the west station straight, bends,
    /// and enters the east station straight, so tracks that meet at a station join smoothly.
    /// Evaluate is O(log points) and allocates nothing.
    /// </summary>
    public sealed class RailTrack
    {
        private const int CurveSegments = 128;

        private readonly Vector3[] _points = new Vector3[CurveSegments + 3];
        private readonly Vector3[] _directions = new Vector3[CurveSegments + 3];
        private readonly float[] _distances = new float[CurveSegments + 3]; // From the west station to each point.

        public RailTrack(Vector3 west, Vector3 east, float straight)
        {
            Vector3 start = west + Vector3.right * straight;
            Vector3 end = east - Vector3.right * straight;
            Vector3 bend = Vector3.right * ((end.x - start.x) * 0.5f);

            int last = _points.Length - 1;
            _points[0] = west;
            _points[last] = east;
            _directions[0] = _directions[last] = Vector3.right;
            for (int i = 0; i <= CurveSegments; i++)
            {
                float t = (float)i / CurveSegments;
                _points[i + 1] = Bezier(start, start + bend, end - bend, end, t);
                _directions[i + 1] = BezierDirection(start, start + bend, end - bend, end, t);
            }

            for (int i = 1; i <= last; i++)
                _distances[i] = _distances[i - 1] + Vector3.Distance(_points[i - 1], _points[i]);
        }

        public float Length => _distances[_distances.Length - 1];

        /// <summary>
        /// Finds the place at a distance from the west station. Distances outside the track continue
        /// straight on, because the ends of a long train reach past the station.
        /// </summary>
        public void Evaluate(float distance, out Vector3 position, out Vector3 direction)
        {
            int last = _points.Length - 1;
            if (distance <= 0f || distance >= Length)
            {
                Vector3 end = distance <= 0f ? _points[0] : _points[last];
                float beyond = distance <= 0f ? distance : distance - Length;
                position = end + Vector3.right * beyond;
                direction = Vector3.right;
                return;
            }

            int low = 0, high = last; // Binary search for the two points around the distance.
            while (high - low > 1)
            {
                int middle = (low + high) / 2;
                if (_distances[middle] <= distance) low = middle;
                else high = middle;
            }

            float t = Mathf.InverseLerp(_distances[low], _distances[high], distance);
            position = Vector3.Lerp(_points[low], _points[high], t);
            direction = Vector3.Lerp(_directions[low], _directions[high], t).normalized;
        }

        private static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
        {
            float u = 1f - t;
            return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
        }

        private static Vector3 BezierDirection(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
        {
            float u = 1f - t;
            return (u * u * (b - a) + 2f * u * t * (c - b) + t * t * (d - c)).normalized;
        }
    }
}
