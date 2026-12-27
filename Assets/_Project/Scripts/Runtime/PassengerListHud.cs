using System.Text;
using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// A table with everybody who boarded today. The L key opens and closes it, a click on a column sorts by it.
    /// It is closed while the player thinks about the next stop, because it shows where the train has been.
    /// </summary>
    public sealed class PassengerListHud : MonoBehaviour
    {
        public const int RowsOnAPage = 10;

        [SerializeField] private TrainController controller;
        [SerializeField] private GameObject panel;
        [SerializeField, Tooltip("In the order of the PassengerColumn enum.")] private Button[] headers;
        [SerializeField, Tooltip("One text for each column, with a line for every passenger.")] private TMP_Text[] columns;
        [SerializeField, Tooltip("Shows which column the list is sorted by.")] private RectTransform arrow;
        [SerializeField] private TMP_Text count;
        [SerializeField] private TMP_Text page;
        [SerializeField] private Button previousPage;
        [SerializeField] private Button nextPage;

        private readonly StringBuilder _lines = new StringBuilder(512);
        private bool _isOpen;
        private int _page, _shownPage = -1, _shownVersion = -1;

        private PassengerLog Log => controller.Game.Log;
        private int LastPage => Mathf.Max(0, (Log.Count - 1) / RowsOnAPage);

        private bool IsAllowed
        {
            get
            {
                TripPhase phase = controller.Game.Phase;
                return phase == TripPhase.Boarding || phase == TripPhase.Moving;
            }
        }

        private void Awake()
        {
            panel.SetActive(false);
            for (int i = 0; i < headers.Length; i++)
            {
                var column = (PassengerColumn)i;
                headers[i].onClick.AddListener(() => SortBy(column));
            }

            previousPage.onClick.AddListener(() => _page--);
            nextPage.onClick.AddListener(() => _page++);
        }

        public void Toggle() => _isOpen = !_isOpen && IsAllowed;

        private void SortBy(PassengerColumn column)
        {
            Log.SortBy(column);
            _page = 0;
        }

        private void LateUpdate()
        {
            if (!controller.IsPaused && Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame) Toggle();
            if (!IsAllowed) _isOpen = false;
            if (panel.activeSelf != _isOpen) panel.SetActive(_isOpen);
            if (!_isOpen) return;

            _page = Mathf.Clamp(_page, 0, LastPage);
            if (_page == _shownPage && Log.Version == _shownVersion) return;
            _shownPage = _page;
            _shownVersion = Log.Version;
            Write();
        }

        private void Write()
        {
            for (int column = 0; column < columns.Length; column++)
            {
                _lines.Clear();
                int first = _page * RowsOnAPage, end = Mathf.Min(first + RowsOnAPage, Log.Count);
                for (int i = first; i < end; i++)
                {
                    if (i > first) _lines.Append('\n');
                    AppendCell(Log[i], (PassengerColumn)column);
                }

                columns[column].SetText(_lines);
            }

            count.SetText("Bugün {0} yolcu", (float)Log.Count);
            page.SetText("Sayfa {0} / {1}", (float)(_page + 1), (float)(LastPage + 1));
            previousPage.interactable = _page > 0;
            nextPage.interactable = _page < LastPage;

            arrow.SetParent(headers[(int)Log.Column].transform, false);
            arrow.localRotation = Quaternion.Euler(0f, 0f, Log.IsDescending ? 180f : 0f); // Points up when the smallest is on top.
        }

        private void AppendCell(Passenger passenger, PassengerColumn column)
        {
            switch (column)
            {
                case PassengerColumn.Number: _lines.Append(passenger.Number); break;
                case PassengerColumn.Name:
                    _lines.Append(passenger.Name);
                    if (passenger.IsVip) _lines.Append(" <color=#FFCA4D>VIP</color>");
                    break;
                case PassengerColumn.Destination: _lines.Append(StationNames.Of(passenger.Destination)); break;
                case PassengerColumn.Fare: _lines.Append(passenger.Fare).Append(" lira"); break;
                default: _lines.Append(StateText(passenger.State)); break;
            }
        }

        private static string StateText(PassengerState state)
        {
            switch (state)
            {
                case PassengerState.Riding: return "Yolda";
                case PassengerState.Happy: return "<color=#8CD98F>Mutlu</color>";
                case PassengerState.Angry: return "<color=#FF9E8A>Kızgın</color>";
                default: return "Bekliyor";
            }
        }
    }
}
