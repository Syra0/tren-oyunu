using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>The shop panel. It is on the screen only while the shop is open, so only at a station.</summary>
    public sealed class ShopHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button wagonButton;
        [SerializeField] private TMP_Text wagonPrice;
        [SerializeField] private Button speedButton;
        [SerializeField] private TMP_Text speedPrice;
        [SerializeField] private Button undoButton;

        private (bool Open, bool CanUndo, int Money, int Wagons, int Speed)? _shown;

        private void Awake()
        {
            wagonButton.onClick.AddListener(() => controller.Game.Shop.TryBuyWagon());
            speedButton.onClick.AddListener(() => controller.Game.Shop.TryBuySpeed());
            undoButton.onClick.AddListener(() => controller.Game.Shop.TryUndo());
        }

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            Shop shop = game.Shop;
            var now = (shop.IsOpen, shop.CanUndo, game.Wallet.Money, game.Upgrades.Wagons, game.Upgrades.SpeedLevel);
            if (_shown.HasValue && _shown.Value.Equals(now)) return;

            _shown = now;
            panel.SetActive(shop.IsOpen);
            wagonButton.interactable = shop.CanBuyWagon;
            speedButton.interactable = shop.CanBuySpeed;
            undoButton.interactable = shop.CanUndo;
            wagonPrice.text = shop.HasWagons ? $"{shop.WagonPrice} lira" : "Tamam";
            speedPrice.text = shop.HasSpeed ? $"{shop.SpeedPrice} lira" : "Tamam";
        }
    }
}
