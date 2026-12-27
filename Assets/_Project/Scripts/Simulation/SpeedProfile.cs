namespace TrenOyunu.Simulation
{
    /// <summary>Makes the train speed up when it leaves a station and slow down before the next one. O(1).</summary>
    public static class SpeedProfile
    {
        /// <summary>Changes steady progress (0 to 1) into the progress of a train with a soft start and stop.</summary>
        /// <param name="ramp">The part of the trip spent speeding up, and again slowing down. Above 0, at most 0.5.</param>
        public static float Ease(float progress, float ramp)
        {
            if (progress > 0.5f) return 1f - Ease(1f - progress, ramp); // The end mirrors the start.

            // Speed grows evenly during the ramp. After it the speed is 1 / (1 - ramp).
            return progress < ramp
                ? progress * progress / (2f * ramp * (1f - ramp))
                : (progress - ramp * 0.5f) / (1f - ramp);
        }
    }
}
