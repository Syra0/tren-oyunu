using System.Collections.Generic;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Shows the passengers of the game: it listens to who comes, boards and gets off, and moves their figures.
    /// Figures are used again after they leave, because making new ones all the time is slow.
    /// </summary>
    public sealed class PassengerCrowd : MonoBehaviour
    {
        private const int Rows = 3, Columns = 19; // Places on a platform, enough for the biggest crowd.
        private const int ReadyPerLook = 14;

        [SerializeField] private TrainController controller;
        [SerializeField, Tooltip("In the order of the Station enum.")] private StationView[] stations;
        [SerializeField] private Transform[] wagons;
        [SerializeField, Tooltip("Places inside a wagon.")] private Vector3[] seats;
        [SerializeField] private PassengerView[] prefabs;

        private readonly Dictionary<Passenger, PassengerView> _views = new Dictionary<Passenger, PassengerView>();
        private readonly List<Passenger> _crowd = new List<Passenger>();    // At the station the train goes to or waits at.
        private readonly List<PassengerView> _oldCrowd = new List<PassengerView>(); // Left behind at the last station.
        private readonly List<PassengerView> _riders = new List<PassengerView>();
        private readonly List<PassengerView> _leaving = new List<PassengerView>();
        private ArrayStack<PassengerView>[] _free;
        private Station? _crowdStation;

        private void Awake()
        {
            _free = new ArrayStack<PassengerView>[prefabs.Length];
            for (int look = 0; look < prefabs.Length; look++)
            {
                _free[look] = new ArrayStack<PassengerView>(32);
                for (int i = 0; i < ReadyPerLook; i++) PutAway(Create(look));
            }
        }

        private void OnEnable()
        {
            PassengerService passengers = controller.Game.Passengers;
            passengers.Came += OnCame;
            passengers.Boarded += OnBoarded;
            passengers.GotOff += OnGotOff;
            passengers.WentBack += OnWentBack;
            controller.Game.Departed += OnDeparted;
        }

        private void OnDisable()
        {
            PassengerService passengers = controller.Game.Passengers;
            passengers.Came -= OnCame;
            passengers.Boarded -= OnBoarded;
            passengers.GotOff -= OnGotOff;
            passengers.WentBack -= OnWentBack;
            controller.Game.Departed -= OnDeparted;
        }

        private void Update()
        {
            for (int i = _leaving.Count - 1; i >= 0; i--)
            {
                if (!_leaving[i].IsGone) continue;
                PutAway(_leaving[i]);
                _leaving.RemoveAt(i);
            }
        }

        private void OnCame(Passenger passenger, Station station)
        {
            if (_crowdStation != station) StartCrowd(station);

            // Steps of 23 visit all 57 places once, and neighbours in the queue do not stand side by side.
            int place = _crowd.Count * 23 % (Rows * Columns);
            float x = (place / Rows - (Columns - 1) * 0.5f) * 0.78f + (passenger.Look % 3 - 1) * 0.1f;
            float z = -2.6f - place % Rows * 0.72f;
            PassengerView view = _free[passenger.Look].TryPop(out PassengerView free) ? free : Create(passenger.Look);
            view.gameObject.SetActive(true);
            view.Stand(transform, PlaceAt(station, x, z), place * 47 % 120 - 60, passenger.IsVip);
            _views.Add(passenger, view);
            _crowd.Add(passenger);
        }

        private void OnBoarded(Passenger passenger, int seat)
        {
            PassengerView view = TakeView(passenger);
            _crowd.Remove(passenger);
            _riders.Add(view);
            Transform wagon = wagons[seat / TrainUpgrades.SeatsPerWagon];
            Vector3 outside = wagon.TransformPoint(0f, 0.8f, -1.9f), inside = wagon.TransformPoint(0f, 1.35f, -0.2f);
            view.GoToSeat(wagon, seats[seat % TrainUpgrades.SeatsPerWagon], outside, inside, seat * 0.09f, 1.7f);
        }

        /// <summary>Called once for each rider, in the order of the seats.</summary>
        private void OnGotOff(Passenger passenger, bool isAngry)
        {
            int seat = controller.Game.Passengers.RiderCount - _riders.Count;
            PassengerView view = _riders[0];
            _riders.RemoveAt(0);
            _leaving.Add(view);
            Transform wagon = wagons[seat / TrainUpgrades.SeatsPerWagon];
            Vector3 outside = wagon.TransformPoint(0f, 0.8f, -1.9f), inside = wagon.TransformPoint(0f, 1.35f, -0.2f);
            float x = (seat % 2 == 0 ? -1f : 1f) * (4f + seat % 7 * 0.5f);
            view.GoAway(transform, inside, outside, PlaceAt(controller.Journey.Current, x, -4.75f), isAngry, seat * 0.07f, 2.4f);
        }

        /// <summary>After a rewind everybody stands at the old place again, and nobody waits at the next station yet.</summary>
        private void OnWentBack(IReadOnlyList<Passenger> passengers, Station station)
        {
            foreach (PassengerView view in _riders) PutAway(view);
            _riders.Clear();
            StartCrowd(station); // Twice, so that the old crowd is empty too.
            StartCrowd(station);
            foreach (Passenger passenger in passengers) OnCame(passenger, station);
        }

        private void OnDeparted()
        {
            for (int i = 0; i < _riders.Count; i++) _riders[i].Sit(); // Nobody is left on the way when time runs fast.
        }

        /// <summary>The people who were left behind stay visible until the train is one station further.</summary>
        private void StartCrowd(Station station)
        {
            foreach (PassengerView view in _oldCrowd) PutAway(view);
            _oldCrowd.Clear();
            foreach (Passenger passenger in _crowd) _oldCrowd.Add(TakeView(passenger));
            _crowd.Clear();
            _crowdStation = station;
        }

        private PassengerView TakeView(Passenger passenger)
        {
            PassengerView view = _views[passenger];
            _views.Remove(passenger);
            return view;
        }

        private Vector3 PlaceAt(Station station, float x, float z) =>
            stations[(int)station].transform.position + new Vector3(x, 0.8f, z);

        private PassengerView Create(int look)
        {
            PassengerView view = Instantiate(prefabs[look], transform);
            view.Look = look;
            return view;
        }

        private void PutAway(PassengerView view)
        {
            view.gameObject.SetActive(false);
            _free[view.Look].Push(view);
        }
    }
}
