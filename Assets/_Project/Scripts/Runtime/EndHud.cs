using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// The screen at the end: after four mistakes in a row, or at 21:00 with the result.
    /// Its buttons start a new game or lead to the main menu.
    /// </summary>
    public sealed class EndHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text summary;
        [SerializeField] private Button again;
        [SerializeField] private Button mainMenu;

        private void Awake()
        {
            panel.SetActive(false);
            mainMenu.onClick.AddListener(() => GameMenu.Restart(true));
            again.onClick.AddListener(() => GameMenu.Restart(false));
        }

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            bool isLost = game.Phase == TripPhase.Lost;
            if (panel.activeSelf || !isLost && game.Phase != TripPhase.DayOver) return;

            TrainUpgrades train = game.Upgrades;
            title.text = isLost ? "Kaybettin!" : train.IsComplete ? "Kazandın!" : "Gün bitti!";
            string reason = isLost ? $"Üst üste {MistakeRules.MistakesToLose} yanlış durak seçtin."
                : train.IsComplete ? "Treni sonuna kadar geliştirdin!"
                : "Treni sonuna kadar geliştiremedin.";
            summary.text = $"{reason}\nVagon: {train.Wagons} / {TrainUpgrades.MostWagons}     Hız: {train.SpeedLevel} / {TrainUpgrades.MostSpeedLevel}"
                + $"\nKalan paran: {game.Wallet.Money} lira";
            panel.SetActive(true);
        }
    }
}
