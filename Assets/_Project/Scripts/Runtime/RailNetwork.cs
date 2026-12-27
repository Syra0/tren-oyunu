using System;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Knows every track in the scene and finds the one between two stations. Find is O(tracks).</summary>
    public sealed class RailNetwork : MonoBehaviour
    {
        [SerializeField] private TrackView[] tracks;

        /// <param name="eastbound">True when the way from one station to the other goes from west to east.</param>
        public TrackView Find(Station from, Station to, out bool eastbound)
        {
            for (int i = 0; i < tracks.Length; i++)
            {
                Station west = tracks[i].West.Station;
                Station east = tracks[i].East.Station;
                eastbound = west == from && east == to;
                if (eastbound || (west == to && east == from)) return tracks[i];
            }

            throw new InvalidOperationException($"There is no track in the scene between {from} and {to}.");
        }
    }
}
