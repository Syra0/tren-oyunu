using UnityEngine;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// One passenger: stands on the platform, hops to a seat, sits, and hops away again.
    /// The arms and legs do not move. Sitting is a second mesh with bent legs.
    /// </summary>
    public sealed class PassengerView : MonoBehaviour
    {
        private enum State { Still, ToSeat, Away, Gone }

        [SerializeField] private MeshFilter body;
        [SerializeField] private Mesh standing;
        [SerializeField] private Mesh sitting;
        [SerializeField] private Transform vipHat;
        [SerializeField] private GameObject angryMark;
        [SerializeField, Min(0f)] private float hopHeight = 0.22f;
        [SerializeField, Tooltip("How much lower the head is when sitting.")] private float sittingDrop = 0.42f;
        [SerializeField, Tooltip("People are smaller in the wagon, so they fit under the roof.")] private float sizeInWagon = 0.8f;

        private readonly Vector3[] _path = new Vector3[4];
        private Transform _wagon;
        private Vector3 _seat;
        private Vector3 _hatPlace;
        private float _delay, _seconds, _duration;
        private State _state;

        /// <summary>From sitting on a seat to standing at the same place, with the head at the same height.</summary>
        private Vector3 StandingAtSeat => Vector3.down * (sittingDrop * sizeInWagon);

        public int Look { get; set; }
        public bool IsGone => _state == State.Gone;

        private void Awake() => _hatPlace = vipHat.localPosition;

        public void Stand(Transform parent, Vector3 position, float turn, bool isVip)
        {
            transform.SetParent(parent, false);
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, turn, 0f));
            vipHat.gameObject.SetActive(isVip);
            angryMark.SetActive(false);
            Pose(false);
            _state = State.Still;
        }

        /// <summary>Hops to the door of the wagon and through it to a seat. The seat is a place inside the wagon.</summary>
        public void GoToSeat(Transform wagon, Vector3 seat, Vector3 outside, Vector3 inside, float delay, float duration)
        {
            _wagon = wagon;
            _seat = seat;
            SetPath(transform.position, outside, inside, wagon.TransformPoint(seat) + StandingAtSeat, delay, duration);
            _state = State.ToSeat;
        }

        /// <summary>Sits down at once, also when still on the way.</summary>
        public void Sit()
        {
            if (_state != State.ToSeat) return;
            transform.SetParent(_wagon, false);
            transform.SetLocalPositionAndRotation(_seat, Quaternion.Euler(0f, 90f, 0f));
            Pose(true);
            _state = State.Still;
        }

        public void GoAway(Transform parent, Vector3 inside, Vector3 outside, Vector3 end, bool isAngry, float delay, float duration)
        {
            transform.SetParent(parent, true);
            angryMark.SetActive(isAngry);
            SetPath(transform.position + StandingAtSeat, inside, outside, end, delay, duration);
            _state = State.Away;
        }

        private void Update()
        {
            if (_state != State.ToSeat && _state != State.Away) return;

            _seconds += Time.deltaTime;
            if (_seconds < _delay) return;

            Pose(false);
            float progress = (_seconds - _delay) / _duration;
            if (progress < 1f) Hop(progress);
            else if (_state == State.ToSeat) Sit();
            else _state = State.Gone;
        }

        private void Hop(float progress)
        {
            // The path has three parts: on the platform, through the door and in the wagon. Away it is the other way round.
            float along = progress * (_path.Length - 1);
            int part = Mathf.Min((int)along, _path.Length - 2);
            Vector3 from = _path[part], to = _path[part + 1];
            float inWagon = Mathf.Clamp01(_state == State.ToSeat ? along - 1f : 2f - along); // 0 outside, 1 inside.
            float height = (angryMark.activeSelf ? hopHeight * 2f : hopHeight) * (1f - inWagon); // No hops under the roof.
            Vector3 up = Vector3.up * (Mathf.Abs(Mathf.Sin(along * Mathf.PI * 2f)) * height);
            Vector3 direction = to - from;
            direction.y = 0f;

            transform.position = Vector3.Lerp(from, to, along - part) + up;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
            float vanishing = _state == State.Away ? Mathf.Clamp01((1f - progress) * 8f) : 1f;
            transform.localScale = Vector3.one * (Mathf.Lerp(1f, sizeInWagon, inWagon) * vanishing);
        }

        private void SetPath(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float delay, float duration)
        {
            _path[0] = a;
            _path[1] = b;
            _path[2] = c;
            _path[3] = d;
            _delay = delay;
            _duration = duration;
            _seconds = 0f;
        }

        private void Pose(bool sits)
        {
            body.sharedMesh = sits ? sitting : standing;
            vipHat.localPosition = sits ? _hatPlace + Vector3.down * sittingDrop : _hatPlace;
            transform.localScale = Vector3.one * (sits ? sizeInWagon : 1f);
        }
    }
}
