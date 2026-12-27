using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>The sound of the rolling train. The faster the train goes, the louder and higher it is.</summary>
    public sealed class TrainSound : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField, Min(1f), Tooltip("At this speed, in metres per second, the sound is at its loudest.")] private float fullSpeed = 25f;
        [SerializeField, Range(0f, 1f)] private float loudest = 0.5f;
        [SerializeField, Min(0.1f), Tooltip("How quickly the sound follows the speed.")] private float reaction = 1.5f;

        private Vector3 _lastPosition;
        private float _strength; // 0 when the train stands still, 1 at full speed.

        private void Start()
        {
            _lastPosition = transform.position;
            source.volume = 0f;
            source.Play();
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            float speed = Vector3.Distance(transform.position, _lastPosition) / Time.deltaTime;
            _lastPosition = transform.position;

            _strength = Mathf.MoveTowards(_strength, Mathf.Clamp01(speed / fullSpeed), reaction * Time.deltaTime);
            source.volume = GameSettings.Effects * loudest * Mathf.Sqrt(_strength); // Heard early, even when the train is still slow.
            source.pitch = Mathf.Lerp(0.6f, 1.4f, _strength);
        }
    }
}
