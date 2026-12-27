using System;
using System.IO;
using TrenOyunu.Runtime;
using UnityEditor;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// Makes every sound of the game from sine waves and noise, saves them as WAV files and puts them into the scene.
    /// No sound comes from the internet, so there is no licence to worry about.
    /// </summary>
    public static class SoundBuilder
    {
        private const string Folder = "Assets/_Project/Audio";
        private const int Rate = 44100; // Samples per second.

        // Notes in hertz.
        private const float G3 = 196f, C4 = 261.6f, E4 = 329.6f, G4 = 392f, C5 = 523.3f, E5 = 659.3f, G5 = 784f, C6 = 1046.5f, E6 = 1318.5f;

        public static void Build(TrainController train)
        {
            Directory.CreateDirectory(Folder);
            AudioSource rolling = AddSource(train.gameObject, 0f);
            rolling.clip = Save("Train", TrainLoop());
            rolling.loop = true;
            var trainSound = train.gameObject.AddComponent<TrainSound>();
            Link(trainSound, "source", rolling);

            var musicHolder = new GameObject("Station Music");
            AudioSource playing = AddSource(musicHolder, 0f);
            playing.clip = Save("StationMusic", Level(WaitingMusic.Create(Rate), 0.8f));
            playing.loop = true;
            var music = musicHolder.AddComponent<StationMusic>();
            Link(music, "controller", train);
            Link(music, "source", playing);

            var holder = new GameObject("Sounds");
            var sounds = holder.AddComponent<GameSounds>();
            Link(sounds, "controller", train);
            Link(sounds, "station", AddSource(holder, 0.55f));
            Link(sounds, "feedback", AddSource(holder, 0.6f));
            Link(sounds, "chime", Save("Chime", Tune(0.35f, 0.9f, E5, C5)));
            Link(sounds, "horn", Save("Horn", Horn()));
            Link(sounds, "coin", Save("Coin", Tune(0.08f, 0.35f, C6, E6)));
            Link(sounds, "right", Save("Right", Tune(0.12f, 0.5f, C5, E5, G5)));
            Link(sounds, "wrong", Save("Wrong", Tune(0.22f, 0.4f, E4, C4)));
            Link(sounds, "buy", Save("Buy", Tune(0.09f, 0.6f, G4, C5, E5, C6)));
            Link(sounds, "rewind", Save("Rewind", Rewind()));
            Link(sounds, "win", Save("Win", Tune(0.17f, 1.3f, C5, E5, G5, E5, G5, C6)));
            Link(sounds, "dayOver", Save("DayOver", Tune(0.32f, 1.2f, G5, E5, C5)));
            Link(sounds, "lose", Save("Lose", Tune(0.32f, 1.2f, G4, E4, C4, G3)));
        }

        private static AudioSource AddSource(GameObject owner, float volume)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // Equally loud from everywhere, also in the map view.
            source.volume = volume;
            return source;
        }

        /// <summary>Notes one after another. Each rings on for a while like a small bell.</summary>
        private static float[] Tune(float secondsPerNote, float ring, params float[] notes)
        {
            var sound = new float[(int)(((notes.Length - 1) * secondsPerNote + ring) * Rate)];
            for (int n = 0; n < notes.Length; n++)
            {
                int start = (int)(n * secondsPerNote * Rate), length = (int)(ring * Rate);
                for (int i = 0; i < length && start + i < sound.Length; i++)
                {
                    float time = (float)i / Rate;
                    float loudness = Mathf.Clamp01(time / 0.005f) * Mathf.Exp(-5f * time / ring) * Mathf.Clamp01((ring - time) / 0.02f);
                    sound[start + i] += loudness * (Wave(notes[n], time) + 0.3f * Wave(2f * notes[n], time) + 0.1f * Wave(3f * notes[n], time));
                }
            }

            return Level(sound, 0.8f);
        }

        /// <summary>Two notes together, softly in and out.</summary>
        private static float[] Horn()
        {
            const float seconds = 0.7f;
            var sound = new float[(int)(seconds * Rate)];
            for (int i = 0; i < sound.Length; i++)
            {
                float time = (float)i / Rate;
                float loudness = Mathf.Clamp01(time / 0.06f) * Mathf.Clamp01((seconds - time) / 0.25f);
                for (int part = 1; part <= 4; part++)
                    sound[i] += loudness / part * (Wave(E4 * part, time) + Wave(G4 * part, time));
            }

            return Level(sound, 0.45f);
        }

        /// <summary>Slides down and up again quickly, like a tape that runs backwards.</summary>
        private static float[] Rewind()
        {
            const float seconds = 1.2f;
            var sound = new float[(int)(seconds * Rate)];
            float turns = 0f;
            for (int i = 0; i < sound.Length; i++)
            {
                float time = (float)i / Rate;
                turns += (420f + 160f * Mathf.Cos(2f * Mathf.PI * 5f * time) - 150f * time) / Rate;
                float loudness = Mathf.Clamp01(time / 0.05f) * Mathf.Clamp01((seconds - time) / 0.4f);
                sound[i] = loudness * (Mathf.Sin(2f * Mathf.PI * turns) + 0.25f * Mathf.Sin(4f * Mathf.PI * turns));
            }

            return Level(sound, 0.45f);
        }

        /// <summary>Two seconds that can be repeated without a gap: a low rumble, a motor hum and wheels on the rail joints.</summary>
        private static float[] TrainLoop()
        {
            const int seconds = 2;
            var sound = new float[seconds * Rate];
            var random = new System.Random(3); // The same seed gives the same sound every time.
            var noise = new float[sound.Length];
            for (int i = 0; i < noise.Length; i++) noise[i] = (float)random.NextDouble() * 2f - 1f;

            // Smoothing takes the hiss out of the noise. The first round only warms up, so the end fits the start.
            float once = 0f, twice = 0f;
            for (int i = 0; i < 2 * sound.Length; i++)
            {
                once += (noise[i % noise.Length] - once) * 0.03f;
                twice += (once - twice) * 0.03f;
                if (i < sound.Length) continue;

                int sample = i - sound.Length;
                float time = (float)sample / Rate;
                sound[sample] = 5f * twice + 0.05f * Wave(110f, time) + 0.03f * Wave(220f, time); // Whole waves in two seconds.
            }

            foreach (float start in new[] { 0.1f, 0.24f, 1.1f, 1.24f }) // Ta-tam ... ta-tam.
                for (int i = 0; i < Rate / 8; i++)
                {
                    float time = (float)i / Rate;
                    float knock = Mathf.Clamp01(time / 0.003f) * Mathf.Exp(-45f * time);
                    sound[(int)(start * Rate) + i] += knock * (0.45f * Wave(95f, time) + 0.25f * once + 0.12f * Wave(310f, time));
                }

            return Level(sound, 0.8f);
        }

        private static float Wave(float hertz, float time) => Mathf.Sin(2f * Mathf.PI * hertz * time);

        /// <summary>Makes the loudest moment exactly this loud.</summary>
        private static float[] Level(float[] sound, float loudest)
        {
            float peak = 0f;
            foreach (float sample in sound) peak = Mathf.Max(peak, Mathf.Abs(sample));
            for (int i = 0; i < sound.Length; i++) sound[i] *= loudest / peak;
            return sound;
        }

        /// <summary>Writes a WAV file: a short header, then one 16-bit number for every sample.</summary>
        private static AudioClip Save(string name, float[] sound)
        {
            string path = $"{Folder}/{name}.wav";
            using (var file = new BinaryWriter(File.Create(path)))
            {
                int bytes = sound.Length * 2;
                file.Write("RIFF".ToCharArray());
                file.Write(36 + bytes);
                file.Write("WAVEfmt ".ToCharArray());
                file.Write(16);           // Size of the format part.
                file.Write((short)1);     // Plain numbers, not compressed.
                file.Write((short)1);     // One channel.
                file.Write(Rate);
                file.Write(Rate * 2);     // Bytes per second.
                file.Write((short)2);     // Bytes per sample.
                file.Write((short)16);    // Bits per sample.
                file.Write("data".ToCharArray());
                file.Write(bytes);
                foreach (float sample in sound) file.Write((short)Math.Round(sample * short.MaxValue));
            }

            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static void Link(UnityEngine.Object target, string field, UnityEngine.Object value) =>
            SceneBuilder.Set(target, field, property => property.objectReferenceValue = value);
    }
}
