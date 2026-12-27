namespace TrenOyunu.Simulation
{
    /// <summary>What the game is doing now. The first four always follow in this order.</summary>
    public enum TripPhase
    {
        ShowingRoute, // Only at the start of an hour, at Merkez.
        Choosing,     // The train waits for the player's answer.
        Boarding,
        Moving,
        Lost,         // Four wrong answers in a row. Nothing happens any more.
        DayOver,      // It is 21:00. The result is how far the train was improved.
        Rewinding     // Time runs backwards, from Moving to Choosing.
    }
}
