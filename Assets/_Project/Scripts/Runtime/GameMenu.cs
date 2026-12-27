using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// The main menu when the game is opened, and the break menu when Esc is pressed. While it is open the train waits.
    /// Behind the main menu the camera slowly goes around the train.
    /// </summary>
    public sealed class GameMenu : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField, Tooltip("The screen of the game, hidden while the menu is open.")] private Canvas gameHud;
        [SerializeField] private GameObject screen;
        [SerializeField] private GameObject buttons;
        [SerializeField] private GameObject settings;
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private TMP_Text playLabel;
        [SerializeField] private Button play;
        [SerializeField] private Button openSettings;
        [SerializeField] private Button closeSettings;
        [SerializeField] private Button mainMenu;
        [SerializeField] private Button quit;
        [SerializeField, Tooltip("Degrees per second behind the main menu.")] private float cameraSpeed = 4f;

        private static bool _startsPlaying; // Survives loading the scene again.
        private bool _isMainMenu;

        public bool IsOpen => screen.activeSelf;

        /// <summary>Starts a new game, with or without the main menu before it.</summary>
        public static void Restart(bool withMainMenu)
        {
            _startsPlaying = !withMainMenu;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>The next time the scene is loaded, the game starts at once.</summary>
        public static void SkipNextMainMenu() => _startsPlaying = true;

        private void Awake()
        {
            GameSettings.Apply();
            play.onClick.AddListener(Close);
            openSettings.onClick.AddListener(() => ShowSettings(true));
            closeSettings.onClick.AddListener(() => ShowSettings(false));
            mainMenu.onClick.AddListener(() => Restart(true));
            quit.onClick.AddListener(Quit);

            bool startsPlaying = _startsPlaying;
            _startsPlaying = false;
            if (startsPlaying) Close();
            else Open(true);
        }

        private void Update()
        {
            if (_isMainMenu && IsOpen) cameraRig.Turn(cameraSpeed * Time.deltaTime);
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

            if (!IsOpen) Open(false);
            else if (settings.activeSelf) ShowSettings(false);
            else if (!_isMainMenu) Close();
        }

        private void Open(bool isMainMenu)
        {
            _isMainMenu = isMainMenu;
            controller.IsPaused = true;
            gameHud.enabled = false;
            subtitle.text = isMainMenu ? "Doğru durağı bul, trenini büyüt!" : "Oyun durdu";
            playLabel.text = isMainMenu ? "Oyna" : "Devam et";
            mainMenu.gameObject.SetActive(!isMainMenu);
            ShowSettings(false);
            screen.SetActive(true);
        }

        private void Close()
        {
            if (_isMainMenu) cameraRig.TurnBack();
            controller.IsPaused = false;
            gameHud.enabled = true;
            screen.SetActive(false);
        }

        private void ShowSettings(bool show)
        {
            settings.SetActive(show);
            buttons.SetActive(!show);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Unity itself stays open.
#else
            Application.Quit();
#endif
        }
    }
}
