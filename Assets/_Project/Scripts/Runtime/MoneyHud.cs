using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Shows the money, the number of passengers, lamps for wagons, speed and mistakes in a row, and a short message about what just happened.</summary>
    public sealed class MoneyHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private TMP_Text money;
        [SerializeField] private TMP_Text riders;
        [SerializeField] private PipRow wagons;
        [SerializeField] private PipRow speed;
        [SerializeField] private PipRow mistakes;
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private TMP_Text message;
        [SerializeField, Min(0.5f)] private float messageSeconds = 5f;
        [SerializeField] private Color good = new Color(0.72f, 0.92f, 0.66f);
        [SerializeField] private Color bad = new Color(1f, 0.62f, 0.54f);

        private int _shownMoney = -1, _shownRiders = -1, _shownSeats = -1, _shownMistakes = -1, _shownWagons = -1, _shownSpeed = -1;
        private float _messageLeft;
        private TripPhase _lastPhase;

        private void OnEnable()
        {
            controller.Game.Arrived += OnArrived;
            controller.Game.RewindStarted += OnRewindStarted;
        }

        private void OnDisable()
        {
            controller.Game.Arrived -= OnArrived;
            controller.Game.RewindStarted -= OnRewindStarted;
        }

        private void Start() => Show($"Hedef: {TrainGame.LastHour}:00'e kadar vagonu ve hızı sona getir!", good);

        private void LateUpdate()
        {
            TrainGame game = controller.Game;
            int moneyNow = game.Wallet.Money, ridersNow = game.Passengers.RiderCount, seatsNow = game.Upgrades.Seats;

            if (_lastPhase != TripPhase.Boarding && game.Phase == TripPhase.Boarding && ridersNow > 0)
                Show($"{ridersNow} yolcu bindi: +{moneyNow - _shownMoney} lira", good);
            _lastPhase = game.Phase;

            if (moneyNow != _shownMoney)
            {
                _shownMoney = moneyNow;
                money.SetText("{0} lira", (float)moneyNow);
            }

            if (ridersNow != _shownRiders || seatsNow != _shownSeats)
            {
                _shownRiders = ridersNow;
                _shownSeats = seatsNow;
                riders.SetText("{0} / {1}", (float)ridersNow, (float)seatsNow);
            }

            if (game.Mistakes.InARow != _shownMistakes)
            {
                _shownMistakes = game.Mistakes.InARow;
                mistakes.Show(_shownMistakes);
            }

            TrainUpgrades train = game.Upgrades;
            if (train.Wagons != _shownWagons || train.SpeedLevel != _shownSpeed)
            {
                _shownWagons = train.Wagons;
                _shownSpeed = train.SpeedLevel;
                wagons.Show(_shownWagons);
                speed.Show(_shownSpeed);
            }

            if (_messageLeft <= 0f || controller.IsPaused) return;
            _messageLeft -= Time.deltaTime;
            if (_messageLeft <= 0f) messagePanel.SetActive(false);
        }

        private void OnArrived(TripResult result)
        {
            if (result.Angry > 0)
            {
                string fine = result.Fine > 0 ? $" Ceza: {result.Fine} lira." : "";
                Show($"Yanlış durak! {result.Angry} yolcu {result.Refund} lirayı geri aldı.{fine}", bad);
            }
            else if (result.Happy > 0) Show($"Doğru durak! {result.Happy} yolcu memnun indi.", good);
        }

        private void OnRewindStarted(int price) => Show($"Zaman geri sarılıyor: -{price} lira. Bir daha seç!", good);

        private void Show(string text, Color colour)
        {
            message.text = text;
            message.color = colour;
            messagePanel.SetActive(true);
            _messageLeft = messageSeconds;
        }
    }
}
