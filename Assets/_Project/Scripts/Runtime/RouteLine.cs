using IronCaravan.Collections;
using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Draws a route like a metro map: a line with a dot and a name for every stop.</summary>
    public sealed class RouteLine : MonoBehaviour
    {
        [SerializeField, Tooltip("As many as the longest route has. A shorter route hides the rest.")] private TMP_Text[] names;
        [SerializeField] private RectTransform line;

        public void Show(DoublyLinkedList<Station> route)
        {
            int used = 0;
            for (var stop = route.Head; stop != null; stop = stop.Next, used++)
            {
                names[used].text = StationNames.Of(stop.Value);
                names[used].rectTransform.anchoredPosition = new Vector2(
                    line.sizeDelta.x * used / (route.Count - 1), names[used].rectTransform.anchoredPosition.y);
            }

            for (int i = 0; i < names.Length; i++) names[i].gameObject.SetActive(i < used);
        }
    }
}
