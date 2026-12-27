using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>After a wrong answer it offers to turn back time for money, with a click or with the R key.</summary>
    public sealed class RewindHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        private int _shownSeconds, _shownPrice;

        private void Awake()
        {
            panel.SetActive(false);
            button.onClick.AddListener(() => controller.Game.Rewind());
        }

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            if (!controller.IsPaused && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) game.Rewind(); // Does nothing when it is not possible.

            bool isOffered = game.IsRewindOffered;
            if (panel.activeSelf != isOffered) panel.SetActive(isOffered);
            if (!isOffered) return;

            button.interactable = game.CanRewind;
            int seconds = Mathf.CeilToInt(game.RewindSecondsLeft), price = game.RewindPrice;
            if (seconds == _shownSeconds && price == _shownPrice) return;
            _shownSeconds = seconds;
            _shownPrice = price;
            label.SetText("Geri sar (R): {0} lira   {1} sn", (float)price, (float)seconds);
        }
    }
}
