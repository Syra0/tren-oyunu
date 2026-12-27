using System;
using System.Collections.Generic;
using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// The people on the platform and in the seats. They come to the platform, those who hear their station
    /// board and pay, and at the next stop everybody gets off. Those who are in the wrong place want their money back.
    /// Boarding is O(n log n) for n waiting people.
    /// </summary>
    public sealed class PassengerService
    {
        public const int LooksCount = 8;
        public const int MostForNextStop = 36, MostForOtherStop = 5;
        private const int FewestForNextStop = 14, FewestForOtherStop = 3;
        private const int LiraPerKilometre = 1, VipChance = 10; // One in ten.

        private readonly ShortestPath _path;
        private readonly Random _random;
        private readonly RingQueue<Passenger> _waiting = new RingQueue<Passenger>(64);
        private readonly MinHeap<Passenger> _boarding = new MinHeap<Passenger>(64);
        private readonly Passenger[] _seats = new Passenger[TrainUpgrades.MostWagons * TrainUpgrades.SeatsPerWagon];

        private readonly List<Passenger> _platformBefore = new List<Passenger>(64); // Who was waiting before the last boarding.
        private int _peopleSoFar;

        public PassengerService(ShortestPath path, Random random)
        {
            _path = path;
            _random = random;
        }

        public event Action<Passenger, Station> Came;
        public event Action<Passenger, int> Boarded;    // With the seat number.
        public event Action<Passenger, bool> GotOff;    // True when angry.

        /// <summary>After a rewind: the people who are waiting again, in their old order, and their station.</summary>
        public event Action<IReadOnlyList<Passenger>, Station> WentBack;

        public int WaitingCount => _waiting.Count;
        public int RiderCount { get; private set; }

        /// <summary>
        /// Fills the platform of a station. Most people want the stop where the train really goes next,
        /// and a few are waiting for other trains. People from the last visit have left.
        /// </summary>
        public void Gather(Station here, Station trainGoesTo)
        {
            _waiting.Clear();
            int left = _random.Next(FewestForNextStop, MostForNextStop + 1);
            int others = 0;
            var othersFor = new int[RailMap.StationCount];
            for (int i = 0; i < othersFor.Length; i++)
            {
                if ((Station)i == here || (Station)i == trainGoesTo) continue;
                othersFor[i] = _random.Next(FewestForOtherStop, MostForOtherStop + 1);
                others += othersFor[i];
            }

            while (left + others > 0) // Mixes the groups: each place in the queue is drawn from all that are left.
            {
                int draw = _random.Next(left + others);
                Station destination = trainGoesTo;
                if (draw < left) left--;
                else
                {
                    draw -= left;
                    int i = 0;
                    while (draw >= othersFor[i]) draw -= othersFor[i++];
                    destination = (Station)i;
                    othersFor[i]--;
                    others--;
                }

                var passenger = new Passenger(destination, _random.Next(VipChance) == 0, _random.Next(LooksCount), ++_peopleSoFar);
                _waiting.Enqueue(passenger);
                Came?.Invoke(passenger, here);
            }
        }

        /// <summary>Everybody who wants the announced station boards while there are seats. Returns the money they pay.</summary>
        public int Board(Station here, Station announced, int seats)
        {
            int people = _waiting.Count;
            _platformBefore.Clear();
            for (int place = 0; place < people; place++)
            {
                Passenger passenger = _waiting.Dequeue();
                _platformBefore.Add(passenger);
                if (passenger.Destination != announced) _waiting.Enqueue(passenger); // Keeps waiting, order unchanged.
                else _boarding.Insert(passenger, passenger.IsVip ? place : place + people); // VIPs before all others.
            }

            int fare = _path.Kilometres(here, announced) * LiraPerKilometre;
            int income = 0;
            while (RiderCount < seats && _boarding.TryExtractMin(out Passenger passenger))
            {
                passenger.Fare = passenger.IsVip ? fare * 2 : fare;
                passenger.State = PassengerState.Riding;
                income += passenger.Fare;
                _seats[RiderCount] = passenger;
                Boarded?.Invoke(passenger, RiderCount);
                RiderCount++;
            }

            while (_boarding.TryExtractMin(out Passenger passenger)) _waiting.Enqueue(passenger); // No seat left.
            return income;
        }

        /// <summary>Undoes the last boarding: everybody stands on the platform again as before.</summary>
        public void GoBack(Station here)
        {
            Array.Clear(_seats, 0, RiderCount);
            RiderCount = 0;
            _waiting.Clear(); // The people at the next station have not come yet.
            foreach (Passenger passenger in _platformBefore)
            {
                passenger.State = PassengerState.Waiting;
                passenger.Fare = 0;
                _waiting.Enqueue(passenger);
            }

            WentBack?.Invoke(_platformBefore, here);
        }

        /// <summary>Everybody gets off. The result says how much money the angry ones take back.</summary>
        public TripResult GetOff(Station here)
        {
            int angry = 0, refund = 0, riders = RiderCount;
            for (int i = 0; i < riders; i++)
            {
                Passenger passenger = _seats[i];
                _seats[i] = null;
                bool isAngry = passenger.Destination != here;
                passenger.State = isAngry ? PassengerState.Angry : PassengerState.Happy;
                if (isAngry)
                {
                    angry++;
                    refund += passenger.Fare;
                }

                GotOff?.Invoke(passenger, isAngry);
            }

            RiderCount = 0;
            return new TripResult(riders - angry, angry, refund);
        }
    }
}
