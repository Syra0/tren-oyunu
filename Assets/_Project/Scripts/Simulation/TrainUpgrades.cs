namespace TrenOyunu.Simulation
{
    /// <summary>How many wagons the train has and how fast it is. The shop changes these.</summary>
    public sealed class TrainUpgrades
    {
        public const int FirstWagons = 2, MostWagons = 4, SeatsPerWagon = 8, MostSpeedLevel = 4;
        private const float SpeedPerLevel = 0.25f;

        public int Wagons { get; internal set; } = FirstWagons;
        public int SpeedLevel { get; internal set; }

        /// <summary>The goal of the game: every wagon and every speed level was bought.</summary>
        public bool IsComplete => Wagons == MostWagons && SpeedLevel == MostSpeedLevel;

        public int Seats => Wagons * SeatsPerWagon;
        public float SpeedFactor => 1f + SpeedLevel * SpeedPerLevel;
    }
}
