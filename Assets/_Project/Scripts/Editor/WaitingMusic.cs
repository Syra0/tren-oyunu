using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// Writes the waiting music of the stations: a slow bossa nova like in a lift, 16 bars that can be repeated without
    /// a gap. A soft piano plays the chords, a bass and a shaker keep the time and small bells play the tune.
    /// Notes are piano key numbers (MIDI): 60 is the middle C and one more is the next key.
    /// </summary>
    public static class WaitingMusic
    {
        private const float BeatSeconds = 0.625f; // 96 beats a minute.
        private const int BeatsPerBar = 4;

        // For every bar: the bass note, then the chord.
        private static readonly int[][] Chords =
        {
            new[] { 36, 52, 55, 59, 62 }, new[] { 45, 52, 55, 60, 64 }, new[] { 38, 53, 57, 60, 64 }, new[] { 43, 53, 57, 59, 64 },
            new[] { 40, 50, 55, 59, 62 }, new[] { 45, 49, 55, 59, 64 }, new[] { 38, 53, 57, 60, 64 }, new[] { 43, 53, 57, 59, 62 },
            new[] { 41, 52, 57, 60, 64 }, new[] { 41, 50, 56, 60, 63 }, new[] { 40, 50, 55, 59, 62 }, new[] { 45, 52, 55, 60, 64 },
            new[] { 38, 53, 57, 60, 64 }, new[] { 43, 53, 57, 59, 64 }, new[] { 36, 52, 55, 59, 62 }, new[] { 43, 53, 57, 59, 62 }
        };

        // The tune, for every bar: beat and note. The last bar rests.
        private static readonly (float Beat, int Note)[][] Tune =
        {
            new[] { (0f, 76), (1.5f, 79), (2.5f, 83) }, new[] { (0f, 81), (1.5f, 79), (2f, 76) },
            new[] { (0f, 77), (1.5f, 81), (2.5f, 84) }, new[] { (0f, 83), (1.5f, 81), (2f, 79) },
            new[] { (0.5f, 79), (1.5f, 83), (2.5f, 86) }, new[] { (0f, 85), (1.5f, 81), (2f, 79) },
            new[] { (0f, 77), (1f, 76), (1.5f, 74), (2.5f, 81) }, new[] { (0f, 79) },
            new[] { (0.5f, 81), (1.5f, 84), (2.5f, 88) }, new[] { (0f, 86), (1.5f, 84), (2f, 80) },
            new[] { (0.5f, 79), (1.5f, 83), (2.5f, 86) }, new[] { (0f, 84), (1.5f, 83), (2f, 81) },
            new[] { (0f, 77), (1f, 81), (1.5f, 84), (2.5f, 81) }, new[] { (0f, 83), (1.5f, 81), (2f, 77) },
            new[] { (0f, 76), (1.5f, 79), (2f, 72) }, new (float, int)[0]
        };

        // When the piano plays, in turn for every second bar. Off the beat, as in a bossa nova.
        private static readonly float[][] PianoBeats = { new[] { 0f, 1.5f, 3f }, new[] { 1f, 2.5f } };

        public static float[] Create(int rate)
        {
            var sound = new float[(int)(Chords.Length * BeatsPerBar * BeatSeconds * rate)];
            for (int bar = 0; bar < Chords.Length; bar++)
            {
                int[] chord = Chords[bar];
                float start = bar * BeatsPerBar;
                AddNote(sound, rate, start, chord[0], 1.1f, 0.3f, 0.5f);
                AddNote(sound, rate, start + 2f, chord[0] + 7, 0.9f, 0.24f, 0.5f);
                foreach (float beat in PianoBeats[bar % 2])
                    for (int i = 1; i < chord.Length; i++) AddNote(sound, rate, start + beat, chord[i], 1.3f, 0.075f, 0.25f);
                foreach (var (beat, note) in Tune[bar]) AddNote(sound, rate, start + beat, note, 1.8f, 0.17f, 0.12f);
            }

            AddShaker(sound, rate);
            return sound;
        }

        /// <summary>One note that starts softly and fades away. Overtone makes it brighter. The end runs on into the start.</summary>
        private static void AddNote(float[] sound, int rate, float beat, int note, float seconds, float loudness, float overtone)
        {
            float hertz = 440f * Mathf.Pow(2f, (note - 69) / 12f);
            int first = (int)(beat * BeatSeconds * rate), length = (int)(seconds * rate);
            for (int i = 0; i < length; i++)
            {
                float time = (float)i / rate, wave = 2f * Mathf.PI * hertz * time;
                float shape = Mathf.Clamp01(time / 0.012f) * Mathf.Exp(-3.2f * time / seconds) * Mathf.Clamp01((seconds - time) / 0.1f);
                sound[(first + i) % sound.Length] += loudness * shape * (Mathf.Sin(wave) + overtone * Mathf.Sin(2f * wave));
            }
        }

        /// <summary>A quiet hiss on every half beat, a little louder off the beat.</summary>
        private static void AddShaker(float[] sound, int rate)
        {
            var random = new System.Random(5); // The same seed gives the same sound every time.
            int hits = Chords.Length * BeatsPerBar * 2, length = rate / 14;
            for (int hit = 0; hit < hits; hit++)
            {
                int first = (int)(hit * 0.5f * BeatSeconds * rate);
                float loudness = hit % 2 == 0 ? 0.012f : 0.022f, last = 0f;
                for (int i = 0; i < length; i++)
                {
                    float noise = (float)random.NextDouble() * 2f - 1f;
                    sound[(first + i) % sound.Length] += loudness * Mathf.Sin(Mathf.PI * i / length) * (noise - last); // Only the high part.
                    last = noise;
                }
            }
        }
    }
}
