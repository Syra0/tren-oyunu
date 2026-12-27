namespace TrenOyunu.Simulation
{
    /// <summary>Where the train was between two stations at one moment. A struct, so recording it makes no garbage.</summary>
    public readonly struct JourneyMoment
    {
        public JourneyMoment(float legKilometres, float stopSecondsLeft, bool isStopped)
        {
            LegKilometres = legKilometres;
            StopSecondsLeft = stopSecondsLeft;
            IsStopped = isStopped;
        }

        public float LegKilometres { get; }
        public float StopSecondsLeft { get; }
        public bool IsStopped { get; }
    }
}
