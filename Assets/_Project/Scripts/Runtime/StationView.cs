using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Marks an object in the scene as one of the stations.</summary>
    public sealed class StationView : MonoBehaviour
    {
        [SerializeField] private Station station;

        public Station Station => station;
    }
}
