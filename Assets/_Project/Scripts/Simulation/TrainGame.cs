using System;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// The rules of the game. At every stop the player announces the next stop and the people who want to go there
    /// board. The train always follows its real route, so a wrong answer carries people to the wrong place.
    /// </summary>
    public sealed class TrainGame
    {
        public const int LastHour = 21; // The day ends when the clock shows this.
        private const int FirstRewindPrice = 40, RewindPriceStep = 20; // In lira. Each rewind makes the next one dearer.
        private const float RewindSpeed = 4f;

        private readonly float _kilometresPerSecond;
        private readonly float _routeSeconds;
        private float _routeSecondsLeft;
        private readonly TimeCompass _compass = new TimeCompass();
        private int _rewinds, _fares; // Fares: what the riders of this trip paid.
        private Station _nextStop, _stopAfterNext; // Remembered on sending the train off.

        public TrainGame(Random random, float kilometresPerSecond, float stopSeconds, float routeSeconds, int startHour = 8)
        {
            _kilometresPerSecond = kilometresPerSecond;
            _routeSeconds = routeSeconds;
            RailMap map = RailMap.CreateDefault();
            Journey = new TrainJourney(new Timetable(), map, kilometresPerSecond, stopSeconds, startHour, true);
            Passengers = new PassengerService(new ShortestPath(map), random);
            Log = new PassengerLog(Passengers);
            StopCounter = new StopCounter(map);
            Quiz = new StopQuiz(random);
            Shop = new Shop(Wallet, Upgrades);
        }

        /// <summary>Everybody got off at a station.</summary>
        public event Action<TripResult> Arrived;

        /// <summary>The train left a station. The people at the next one are already waiting.</summary>
        public event Action Departed;

        /// <summary>Time starts to run backwards. The number is the price that was paid.</summary>
        public event Action<int> RewindStarted;

        public TrainJourney Journey { get; }
        public PassengerService Passengers { get; }
        public PassengerLog Log { get; }
        public StopCounter StopCounter { get; }
        public StopQuiz Quiz { get; }
        public Wallet Wallet { get; } = new Wallet();
        public TrainUpgrades Upgrades { get; } = new TrainUpgrades();
        public Shop Shop { get; }
        public MistakeRules Mistakes { get; } = new MistakeRules();
        public TripPhase Phase { get; private set; }

        /// <summary>The player's answer. Empty before an answer and when the train was sent off without one.</summary>
        public Station? Announced { get; private set; }

        public int RewindPrice => FirstRewindPrice + _rewinds * RewindPriceStep;

        /// <summary>How long the wrong answer can still be taken back.</summary>
        public float RewindSecondsLeft => _compass.SecondsLeft;

        /// <summary>Only on the way, when the signs already show that the answer was wrong, as long as its moment is remembered.</summary>
        public bool IsRewindOffered => Phase == TripPhase.Moving && Announced != null && Announced != _nextStop && RewindSecondsLeft > 0f;

        /// <summary>The riders get their fares back, so that money cannot pay for it.</summary>
        public bool CanRewind => IsRewindOffered && Wallet.Money - _fares >= RewindPrice;

        /// <summary>
        /// What the signs show. Nothing while the player thinks, then the announced stop,
        /// and on the way the stop where the train really goes.
        /// </summary>
        public Station? ShownStop
        {
            get
            {
                if (Phase == TripPhase.Moving) return Journey.NextStop;
                return Phase == TripPhase.Boarding ? Announced ?? Journey.NextStop : (Station?)null;
            }
        }

        /// <summary>Lets the first people come. Call it once, when everybody who listens to the events is ready.</summary>
        public void Begin()
        {
            Passengers.Gather(Journey.Current, Journey.NextStop);
            StartStop();
        }

        public void Advance(float seconds)
        {
            if (Phase == TripPhase.ShowingRoute)
            {
                _routeSecondsLeft -= seconds;
                if (_routeSecondsLeft <= 0f) Phase = TripPhase.Choosing;
                return;
            }

            if (Phase == TripPhase.Choosing || Phase == TripPhase.Lost || Phase == TripPhase.DayOver) return;

            if (Phase == TripPhase.Rewinding)
            {
                if (_compass.TryRewind(seconds * RewindSpeed, out JourneyMoment moment)) Journey.GoBackTo(moment);
                else FinishRewind();
                return;
            }

            Journey.KilometresPerSecond = _kilometresPerSecond * Upgrades.SpeedFactor;
            Journey.Advance(seconds);
            _compass.Record(Journey.Moment, seconds);
            // One long step can both leave this station and reach the next one.
            if (Phase == TripPhase.Boarding && (!Journey.IsStopped || Journey.IsHeld)) Depart();
            if (Phase == TripPhase.Moving && Journey.IsHeld) Arrive();
        }

        /// <summary>Announces one of the four choices. The people who want to go there board and pay.</summary>
        public void Choose(int option)
        {
            if (Phase != TripPhase.Choosing) return;
            Station announced = Quiz.Option(option);
            Announced = announced;
            _fares = Passengers.Board(Journey.Current, announced, Upgrades.Seats);
            Wallet.Earn(_fares);
            SendOff();
        }

        /// <summary>Pays for going back to the moment before the wrong answer.</summary>
        public void Rewind()
        {
            if (!CanRewind) return;
            int price = RewindPrice;
            Wallet.Pay(_fares + price);
            _rewinds++;
            Phase = TripPhase.Rewinding;
            RewindStarted?.Invoke(price);
        }

        private void FinishRewind()
        {
            Journey.GoBackToStation();
            Passengers.GoBack(Journey.Current);
            Announced = null;
            Shop.Open();
            Phase = TripPhase.Choosing;
        }

        /// <summary>Sends the train off empty, without an answer.</summary>
        public void Skip()
        {
            if (Phase == TripPhase.ShowingRoute || Phase == TripPhase.Choosing) SendOff();
        }

        private void SendOff()
        {
            _nextStop = Journey.NextStop;
            _stopAfterNext = Journey.StopAfterNext;
            Shop.Close();
            _compass.Start();
            Journey.Release();
            Phase = TripPhase.Boarding;
        }

        private void Depart()
        {
            Phase = TripPhase.Moving;
            Passengers.Gather(_nextStop, _stopAfterNext);
            Departed?.Invoke();
        }

        private void Arrive()
        {
            TripResult result = Passengers.GetOff(Journey.Current);
            Log.Update();
            Wallet.Pay(result.Refund); // Always there: nothing can be bought between two stations.
            int fine = CheckAnswer();
            Wallet.Pay(fine);

            if (Mistakes.IsLost) Phase = TripPhase.Lost;
            else if (Journey.Hour == LastHour) Phase = TripPhase.DayOver;
            else StartStop();
            Arrived?.Invoke(new TripResult(result.Happy, result.Angry, result.Refund, fine));
        }

        /// <summary>Counts mistakes in a row. Returns the fine, but never more than the player has.</summary>
        private int CheckAnswer()
        {
            if (Announced == null) return 0; // Sent off without an answer: neither right nor wrong.
            if (Announced != Journey.Current) return Math.Min(Mistakes.AddMistake(), Wallet.Money);

            Mistakes.Forgive();
            return 0;
        }

        private void StartStop()
        {
            Announced = null;
            Quiz.Ask(Journey.Current, Journey.NextStop);
            Shop.Open();
            bool newHour = Journey.Current == Station.Merkez;
            _routeSecondsLeft = _routeSeconds;
            Phase = newHour ? TripPhase.ShowingRoute : TripPhase.Choosing;
        }
    }
}
