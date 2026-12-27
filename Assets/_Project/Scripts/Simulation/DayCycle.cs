using System;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// How light it is at an hour of the day. The sun rises between 08:00 and 09:00
    /// and sets between 19:00 and 20:00. O(1).
    /// </summary>
    public static class DayCycle
    {
        private const float DawnStart = 8f, DuskStart = 19f; // Both last one hour.

        /// <summary>0 in the night, 1 in the day, between them while the sun rises or sets.</summary>
        public static float Daylight(int hour, int minute)
        {
            float time = hour + minute / 60f;
            float risen = Math.Clamp(time - DawnStart, 0f, 1f);
            float set = Math.Clamp(time - DuskStart, 0f, 1f);
            return risen - set;
        }

        /// <summary>True when the train needs its lights.</summary>
        public static bool IsDark(int hour, int minute) => Daylight(hour, minute) < 0.5f;
    }
}
