using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TrenOyunu.Runtime
{
    /// <summary>
    /// Follows the train from slightly above. Dragging with the mouse, or A and D, or the arrow keys turn the camera
    /// around the train, and C turns it back.
    /// It never goes into a building or a hill. The M key switches to a view of the whole map and back.
    /// </summary>
    [DefaultExecutionOrder(100)] // After TrainView, so the camera sees where the train is in this frame.
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private TrainController controller;
        [SerializeField] private Vector3 followOffset = new Vector3(15f, 12.5f, -25f);
        [SerializeField, Tooltip("How far above the rails the camera looks.")] private float lookHeight = 5.5f;
        [SerializeField] private Vector3 mapCentre = new Vector3(0f, 0f, 30f);
        [SerializeField] private Vector3 mapOffset = new Vector3(0f, 830f, -660f);
        [SerializeField, Tooltip("Shown only on the map: names and the train marker.")] private GameObject[] mapMarkers;
        [SerializeField, Min(0.1f)] private float smoothing = 5f;
        [SerializeField, Min(1f), Tooltip("Degrees per second while a key is held.")] private float keySpeed = 80f;
        [SerializeField, Min(1f), Tooltip("Degrees for dragging across the whole screen.")] private float dragDegrees = 200f;
        [SerializeField, Min(0.1f)] private float turnSmoothing = 10f;
        [SerializeField, Min(0.1f), Tooltip("How far the camera stays away from walls and hills.")] private float bodySize = 1.2f;

        private bool _showsMap;
        private bool _isDragging;
        private float _wantedTurn, _turn; // Degrees around the train. 0 is the usual view.

        private void Start()
        {
            ShowMap(false);
            transform.SetPositionAndRotation(WantedPosition, WantedRotation);
        }

        private Vector3 LookPoint => target.position + Vector3.up * lookHeight;

        /// <summary>From the point the camera looks at to the camera.</summary>
        private Vector3 WayOut => Quaternion.Euler(0f, _turn, 0f) * followOffset - Vector3.up * lookHeight;

        private Vector3 WantedPosition => _showsMap ? mapCentre + mapOffset : LookPoint + StopAtWalls(LookPoint, WayOut);
        private Quaternion WantedRotation => Quaternion.LookRotation(_showsMap ? -mapOffset : -WayOut);

        /// <summary>Comes closer to the train when a building or a hill is in the way.</summary>
        private Vector3 StopAtWalls(Vector3 from, Vector3 way) =>
            Physics.SphereCast(from, bodySize, way, out RaycastHit wall, way.magnitude) ? way.normalized * wall.distance : way;

        private void LateUpdate()
        {
            Keyboard keyboard = Keyboard.current;
            if (controller.IsPaused) _isDragging = false; // The menu is open.
            else
            {
                if (keyboard != null && keyboard.mKey.wasPressedThisFrame) ShowMap(!_showsMap);
                if (!_showsMap) ReadTurn(keyboard, Mouse.current);
            }

            float turnStep = 1f - Mathf.Exp(-turnSmoothing * Time.deltaTime);
            _turn = Mathf.Lerp(_turn, _wantedTurn, turnStep);

            float step = 1f - Mathf.Exp(-smoothing * Time.deltaTime); // The same speed at every frame rate.
            Vector3 position = Vector3.Lerp(transform.position, WantedPosition, step);
            // The smooth way to the wanted place can also cut a corner. Far away it is still coming back from the map.
            Vector3 way = position - LookPoint;
            if (!_showsMap && way.magnitude < WayOut.magnitude * 1.2f) position = LookPoint + StopAtWalls(LookPoint, way);
            transform.SetPositionAndRotation(position, Quaternion.Slerp(transform.rotation, WantedRotation, step));
        }

        /// <summary>Turns the camera around the train by this many degrees.</summary>
        public void Turn(float degrees) => _wantedTurn += degrees;

        /// <summary>Goes back to the usual view, the short way, also after several rounds.</summary>
        public void TurnBack()
        {
            _turn = Mathf.DeltaAngle(0f, _turn);
            _wantedTurn = 0f;
        }

        private void ReadTurn(Keyboard keyboard, Mouse mouse)
        {
            if (keyboard != null)
            {
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) _wantedTurn += keySpeed * Time.deltaTime;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) _wantedTurn -= keySpeed * Time.deltaTime;
                if (keyboard.cKey.wasPressedThisFrame) TurnBack();
            }

            if (mouse == null) return;
            if (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
                _isDragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(); // Not from a button.
            if (!mouse.leftButton.isPressed && !mouse.rightButton.isPressed) _isDragging = false;
            if (_isDragging) _wantedTurn -= mouse.delta.x.ReadValue() / Screen.width * dragDegrees; // The world follows the hand.
        }

        private void ShowMap(bool show)
        {
            _showsMap = show;
            _isDragging = false;
            RenderSettings.fog = !show; // The map is seen from so far away that fog would hide it.
            for (int i = 0; i < mapMarkers.Length; i++) mapMarkers[i].SetActive(show);
        }
    }
}
