using TrenOyunu.Simulation;
using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>Changes the sun, the sky and the fog with the game clock. At night the sun works as a weak, blue moon.</summary>
    public sealed class DayNight : MonoBehaviour
    {
        [SerializeField] private TrainController controller;
        [SerializeField] private Light sun;
        [SerializeField] private Camera view;

        [Header("Night")]
        [SerializeField] private Color moonColour = new Color(0.55f, 0.65f, 0.95f);
        [SerializeField, Min(0f)] private float moonIntensity = 0.3f;
        [SerializeField] private Color nightSky = new Color(0.06f, 0.08f, 0.16f);
        [SerializeField, Range(0f, 1f)] private float nightAmbient = 0.28f;

        [Header("Sunrise and sunset")]
        [SerializeField] private Color lowSunColour = new Color(1f, 0.66f, 0.42f);
        [SerializeField] private Color lowSunSky = new Color(0.9f, 0.66f, 0.52f);

        // The scene is lit for the day, so the day values are read from it.
        private Color _sunColour, _sky, _ambientSky, _ambientEquator, _ambientGround;
        private float _sunIntensity;
        private int _shownTime = -1;

        private void Awake()
        {
            _sunColour = sun.color;
            _sunIntensity = sun.intensity;
            _sky = view.backgroundColor;
            _ambientSky = RenderSettings.ambientSkyColor;
            _ambientEquator = RenderSettings.ambientEquatorColor;
            _ambientGround = RenderSettings.ambientGroundColor;
        }

        private void LateUpdate()
        {
            TrainJourney journey = controller.Journey;
            int time = journey.Hour * 60 + journey.Minute;
            if (time == _shownTime) return;

            _shownTime = time;
            Show(DayCycle.Daylight(journey.Hour, journey.Minute));
        }

        private void Show(float daylight)
        {
            sun.color = Blend(moonColour, lowSunColour, _sunColour, daylight);
            sun.intensity = Mathf.Lerp(moonIntensity, _sunIntensity, daylight);

            Color sky = Blend(nightSky, lowSunSky, _sky, daylight);
            view.backgroundColor = sky;
            RenderSettings.fogColor = sky;

            float ambient = Mathf.Lerp(nightAmbient, 1f, daylight);
            RenderSettings.ambientSkyColor = _ambientSky * ambient;
            RenderSettings.ambientEquatorColor = _ambientEquator * ambient;
            RenderSettings.ambientGroundColor = _ambientGround * ambient;
        }

        private static Color Blend(Color night, Color lowSun, Color day, float daylight) =>
            daylight < 0.5f ? Color.Lerp(night, lowSun, daylight * 2f) : Color.Lerp(lowSun, day, daylight * 2f - 1f);
    }
}
