using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player
{
    /// <summary>
    /// Rotates the player's aim pivot toward the mouse cursor position in world space.
    /// </summary>
    public class PlayerAim : MonoBehaviour
    {
        [SerializeField] private Transform _aimPivot;
        [SerializeField] private Camera _camera;
        [SerializeField] private float _rotationOffsetDegrees = -90f;
        [SerializeField] private float _rotationSmoothSpeed = 20f;

        private Vector2 _aimDirection = Vector2.right;

        /// <summary>
        /// Gets the normalized direction from the player toward the mouse cursor.
        /// </summary>
        public Vector2 AimDirection => _aimDirection;

        /// <summary>
        /// Gets whether a valid aim direction is currently available.
        /// </summary>
        public bool HasAim => _aimDirection.sqrMagnitude > 0.0001f;

        /// <summary>
        /// Caches the camera reference, falling back to the main camera when unassigned.
        /// </summary>
        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
        }

        /// <summary>
        /// Computes the aim direction and rotates the aim pivot toward the mouse cursor each frame.
        /// </summary>
        private void Update()
        {
            if (Mouse.current == null || _camera == null || _aimPivot == null) return;

            Vector2 mouseScreen = Mouse.current.position.ReadValue();
            Vector3 mouseWorld = _camera.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = 0f;

            Vector2 direction = (Vector2)mouseWorld - (Vector2)transform.position;
            if (direction.sqrMagnitude < 0.0001f) return;

            _aimDirection = direction.normalized;

            float targetAngle = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg + _rotationOffsetDegrees;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

            // Slerp keeps rotation snappy but not jittery on small cursor movements.
            _aimPivot.rotation = Quaternion.Slerp(_aimPivot.rotation, targetRotation, _rotationSmoothSpeed * Time.deltaTime);
        }
    }
}