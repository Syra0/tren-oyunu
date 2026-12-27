using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>The settings page of the menu: three sliders for the sound and a button for full screen or window.</summary>
    public sealed class SettingsHud : MonoBehaviour
    {
        [SerializeField] private Slider master;
        [SerializeField] private Slider music;
        [SerializeField] private Slider effects;
        [SerializeField, Tooltip("In the order of the sliders.")] private TMP_Text[] percents;
        [SerializeField] private Button fullScreen;
        [SerializeField] private TMP_Text fullScreenLabel;

        private bool? _shownFullScreen;

        private void Awake()
        {
            master.onValueChanged.AddListener(value => { GameSettings.Master = value; ShowPercents(); });
            music.onValueChanged.AddListener(value => { GameSettings.Music = value; ShowPercents(); });
            effects.onValueChanged.AddListener(value => { GameSettings.Effects = value; ShowPercents(); });
            fullScreen.onClick.AddListener(ChangeFullScreen);
        }

        private void OnEnable()
        {
            master.SetValueWithoutNotify(GameSettings.Master);
            music.SetValueWithoutNotify(GameSettings.Music);
            effects.SetValueWithoutNotify(GameSettings.Effects);
            ShowPercents();
        }

        private void OnDisable() => PlayerPrefs.Save();

        private void Update()
        {
            if (_shownFullScreen == Screen.fullScreen) return; // It changes one frame after the click, or with Alt+Enter.
            _shownFullScreen = Screen.fullScreen;
            fullScreenLabel.text = Screen.fullScreen ? "Tam ekran: Açık" : "Tam ekran: Kapalı";
        }

        private void ShowPercents()
        {
            percents[0].SetText("%{0}", Mathf.Round(master.value * 100f));
            percents[1].SetText("%{0}", Mathf.Round(music.value * 100f));
            percents[2].SetText("%{0}", Mathf.Round(effects.value * 100f));
        }

        private static void ChangeFullScreen()
        {
            Resolution screen = Screen.currentResolution;
            if (Screen.fullScreen) Screen.SetResolution(screen.width * 3 / 4, screen.height * 3 / 4, FullScreenMode.Windowed);
            else Screen.SetResolution(screen.width, screen.height, FullScreenMode.FullScreenWindow);
        }
    }
}
