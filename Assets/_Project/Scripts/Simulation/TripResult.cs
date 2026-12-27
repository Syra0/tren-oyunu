namespace TrenOyunu.Simulation
{
    /// <summary>What happened to the passengers at the end of a trip.</summary>
    public readonly struct TripResult
    {
        public TripResult(int happy, int angry, int refund, int fine = 0)
        {
            Happy = happy;
            Angry = angry;
            Refund = refund;
            Fine = fine;
        }

        public int Happy { get; }
        public int Angry { get; }
        public int Refund { get; }

        /// <summary>What the player paid on top of the refund, for wrong answers in a row.</summary>
        public int Fine { get; }
    }
}
