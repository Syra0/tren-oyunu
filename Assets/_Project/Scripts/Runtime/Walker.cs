using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>A person who hops back and forth on flat ground. Legs do not move, as designed.</summary>
    public sealed class Walker : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float distance = 6f;
        [SerializeField, Min(0.1f)] private float speed = 1.2f;
        [SerializeField, Min(0f)] private float hopHeight = 0.18f;
        [SerializeField, Min(0.1f)] private float hopLength = 0.7f;

        private Vector3 _start;
        private Vector3 _direction;
        private float _travelled;

        private void Start()
        {
            _start = transform.position;
            _direction = transform.forward;
        }

        private void Update()
        {
            _travelled = Mathf.Repeat(_travelled + speed * Time.deltaTime, distance * 2f);
            bool goingBack = _travelled > distance;
            float along = goingBack ? distance * 2f - _travelled : _travelled;
            float hop = Mathf.Abs(Mathf.Sin(_travelled / hopLength * Mathf.PI)) * hopHeight;

            transform.SetPositionAndRotation(
                _start + _direction * along + Vector3.up * hop,
                Quaternion.LookRotation(goingBack ? -_direction : _direction));
        }
    }
}
