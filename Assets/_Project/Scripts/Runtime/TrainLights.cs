using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Turns the train's lights on when it gets dark and off in the morning. Only the leading cab lights the track.</summary>
    public sealed class TrainLights : MonoBehaviour
    {
        private static readonly int EmissionColour = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private TrainController controller;
        [SerializeField] private Light frontHeadlight;
        [SerializeField] private Light rearHeadlight;
        [SerializeField] private Light[] wagonLights;
        [SerializeField, Tooltip("Windows and lamps that shine at night.")] private Renderer[] glowing;
        [SerializeField] private Color glow = new Color(1f, 0.82f, 0.5f);

        private MaterialPropertyBlock _properties;
        private bool? _isOn;

        private void Awake() => _properties = new MaterialPropertyBlock();

        private void LateUpdate()
        {
            TrainJourney journey = controller.Journey;
            bool on = DayCycle.IsDark(journey.Hour, journey.Minute);
            frontHeadlight.enabled = on && !journey.IsReturning;
            rearHeadlight.enabled = on && journey.IsReturning;
            if (_isOn == on) return;

            _isOn = on;
            for (int i = 0; i < wagonLights.Length; i++) wagonLights[i].enabled = on;

            // A property block changes only these objects and leaves the material file as it is.
            _properties.SetColor(EmissionColour, on ? glow : Color.black);
            for (int i = 0; i < glowing.Length; i++) glowing[i].SetPropertyBlock(_properties);
        }
    }
}
