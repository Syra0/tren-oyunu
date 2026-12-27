namespace TrenOyunu.Simulation
{
    /// <summary>A person who wants to go to one station. VIPs board first and pay double.</summary>
    public sealed class Passenger
    {
        public Passenger(Station destination, bool isVip, int look, int number = 0)
        {
            Number = number;
            Destination = destination;
            IsVip = isVip;
            Look = look;
        }

        /// <summary>Counts up from 1 as people come to the platforms.</summary>
        public int Number { get; }

        public string Name => PassengerNames.Of(Number);
        public Station Destination { get; }
        public bool IsVip { get; }

        /// <summary>Which of the person models is shown.</summary>
        public int Look { get; }

        public PassengerState State { get; internal set; }

        /// <summary>What this passenger paid on boarding, in lira.</summary>
        public int Fare { get; internal set; }
    }
}
