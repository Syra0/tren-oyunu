using TMPro;
using TrenOyunu.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Shows the route for a moment at the start of an hour, and at every stop the four choices for the next stop.
    /// A choice is made with a click or with the keys 1 to 4.
    /// </summary>
    public sealed class StopChoiceHud : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private GameObject routePanel;
        [SerializeField] private RouteLine route;
        [SerializeField] private GameObject choicePanel;
        [SerializeField] private Button[] buttons;
        [SerializeField] private TMP_Text[] labels;

        private TripPhase? _shown;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int option = i; // Each button remembers its own number.
                buttons[i].onClick.AddListener(() => controller.Game.Choose(option));
            }
        }

        private void Update()
        {
            TrainGame game = controller.Game;
            if (game.Phase == TripPhase.Choosing && !controller.IsPaused && Keyboard.current != null)
                for (int i = 0; i < buttons.Length; i++)
                    if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame || Keyboard.current[Key.Numpad1 + i].wasPressedThisFrame)
                        game.Choose(i);

            if (_shown == game.Phase) return;

            _shown = game.Phase;
            routePanel.SetActive(_shown == TripPhase.ShowingRoute);
            choicePanel.SetActive(_shown == TripPhase.Choosing);
            if (_shown == TripPhase.ShowingRoute) route.Show(game.Journey.Route);
            if (_shown == TripPhase.Choosing)
                for (int i = 0; i < labels.Length; i++) labels[i].text = StationNames.Of(game.Quiz.Option(i));
        }
    }
}
