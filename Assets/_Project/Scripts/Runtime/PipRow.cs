using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>A row of small lamps that shows a count, for example 3 of 4 wagons.</summary>
    public sealed class PipRow : MonoBehaviour
    {
        [SerializeField] private Image[] pips;
        [SerializeField] private Color on = Color.white;
        [SerializeField] private Color off = Color.gray;

        public int Lit { get; private set; }

        public void Show(int count)
        {
            Lit = count;
            for (int i = 0; i < pips.Length; i++) pips[i].color = i < count ? on : off;
        }
    }
}
