using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// How loud the player wants everything, from 0 to 1. It is remembered on this computer, also after the game was closed.
    /// The values are kept here too, because reading them from the computer in every frame would be slow.
    /// </summary>
    public static class GameSettings
    {
        private const string MasterKey = "Sound.Master", MusicKey = "Sound.Music", EffectsKey = "Sound.Effects";

        private static float _master = PlayerPrefs.GetFloat(MasterKey, 1f);
        private static float _music = PlayerPrefs.GetFloat(MusicKey, 0.5f);
        private static float _effects = PlayerPrefs.GetFloat(EffectsKey, 1f);

        public static float Master
        {
            get => _master;
            set
            {
                Save(MasterKey, ref _master, value);
                Apply();
            }
        }

        public static float Music { get => _music; set => Save(MusicKey, ref _music, value); }
        public static float Effects { get => _effects; set => Save(EffectsKey, ref _effects, value); }

        /// <summary>The master value works on everything that is heard. Call it once when the game starts.</summary>
        public static void Apply() => AudioListener.volume = _master;

        private static void Save(string key, ref float field, float value)
        {
            field = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(key, field);
        }
    }
}
