using System.Collections.Generic;
using TrenOyunu.Runtime;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// The shape of the ground. The ground follows the height of the tracks near it, is flat around stations,
    /// rises into hills far away and sinks under water. Every question costs O(track points).
    /// </summary>
    public sealed class Landscape
    {
        /// <summary>An oval of water: centre, half sizes and the height of its surface.</summary>
        public readonly struct Water
        {
            public readonly float X, Z, HalfX, HalfZ, Level;

            public Water(float x, float z, float halfX, float halfZ, float level)
            {
                X = x; Z = z; HalfX = halfX; HalfZ = halfZ; Level = level;
            }

            /// <summary>0 in the middle, 1 on the edge, more outside.</summary>
            public float Reach(float x, float z)
            {
                float dx = (x - X) / HalfX, dz = (z - Z) / HalfZ;
                return Mathf.Sqrt(dx * dx + dz * dz);
            }
        }

        public const float West = -640f, East = 640f, South = -420f, North = 480f;

        private const float BelowRails = 0.35f; // The gravel stands this much above the ground.

        private readonly List<Vector3> _trackPoints = new List<Vector3>();
        private readonly Vector3[] _stations;
        private readonly Vector3 _city;

        public Landscape(IEnumerable<RailTrack> tracks, Vector3[] stations, Vector3 city, Water[] waters)
        {
            foreach (RailTrack track in tracks)
                for (float d = 0f; d <= track.Length; d += 3f)
                {
                    track.Evaluate(d, out Vector3 point, out _);
                    _trackPoints.Add(point);
                }

            _stations = stations;
            _city = city;
            Waters = waters;
        }

        public Water[] Waters { get; }

        public float Height(float x, float z)
        {
            float weights = 0f, sum = 0f, nearest = float.MaxValue;
            foreach (Vector3 point in _trackPoints)
            {
                float dx = x - point.x, dz = z - point.z, square = dx * dx + dz * dz;
                float weight = 1f / ((square + 0.5f) * (square + 0.5f) * (square + 0.5f)); // Near tracks count most.
                weights += weight;
                sum += weight * point.y;
                nearest = Mathf.Min(nearest, square);
            }

            nearest = Mathf.Sqrt(nearest);
            float height = sum / weights - BelowRails;
            float cityDistance = Vector2.Distance(new Vector2(x, z), new Vector2(_city.x, _city.z));
            float hills = (Mathf.PerlinNoise(x / 85f + 50f, z / 85f + 50f) - 0.3f) * 26f;
            height += hills * Smooth(30f, 120f, nearest) * Smooth(170f, 260f, cityDistance);

            foreach (Vector3 station in _stations)
            {
                float dx = (x - station.x) / 1.5f, dz = z - station.z;
                height = Mathf.Lerp(station.y - BelowRails, height, Smooth(10f, 22f, Mathf.Sqrt(dx * dx + dz * dz)));
            }

            foreach (Water water in Waters)
            {
                float depth = 1f - Smooth(0.85f, 1.5f, water.Reach(x, z));
                height = Mathf.Lerp(height, water.Level - 4f, depth * Smooth(8f, 22f, nearest));
            }

            return height;
        }

        /// <summary>
        /// True when something of this half size can stand here: out of the water, off the tracks,
        /// and not between a track and the camera, which looks from the south-east.
        /// </summary>
        public bool IsFree(float x, float z, float halfSize, float southOfTrack)
        {
            foreach (Water water in Waters)
                if (water.Reach(x, z) < 1.3f && Height(x, z) < water.Level + 0.6f) return false;

            foreach (Vector3 point in _trackPoints)
            {
                float dx = x - point.x, dz = z - point.z;
                float gap = (dz < 0f ? southOfTrack : 4.5f) + halfSize;
                if (dx * dx + dz * dz < gap * gap) return false;
            }

            return true;
        }

        /// <summary>How close a point is to the shore, measured over the ground: 1 on the shore, 0 far from it.</summary>
        public float Shore(float x, float z, float height)
        {
            float shore = 0f;
            foreach (Water water in Waters)
                shore = Mathf.Max(shore, (1f - Smooth(1.2f, 1.6f, water.Reach(x, z))) * (1f - Smooth(1f, 2.2f, height - water.Level)));
            return shore;
        }

        public static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }
}
