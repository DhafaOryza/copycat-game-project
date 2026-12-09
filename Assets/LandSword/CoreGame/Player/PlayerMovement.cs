using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player
{
    /// <summary>
    /// Handles top-down movement for the player using Rigidbody2D and the new Input System.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;

        private Rigidbody2D _rigidbody;
        private InputAction _moveAction;
        private Vector2 _moveInput;

        /// <summary>
        /// Gets the current normalized move input of the player.
        /// </summary>
        public Vector2 MoveInput => _moveInput;

        /// <summary>
        /// Gets whether the player is currently moving.
        /// </summary>
        public bool IsMoving => _moveInput.sqrMagnitude > 0.01f;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;

            _moveAction = new InputAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            _moveAction.AddBinding("<Gamepad>/leftStick");
        }

        private void OnEnable() => _moveAction.Enable();
        private void OnDisable() => _moveAction.Disable();
        private void OnDestroy() => _moveAction.Dispose();

        /// <summary>
        /// Reads input each frame and updates animator parameters.
        /// </summary>
        private void Update()
        {
            // Clamp magnitude to prevent faster diagonal movement
            _moveInput = Vector2.ClampMagnitude(_moveAction.ReadValue<Vector2>(), 1f);
        }

        /// <summary>
        /// Applies physics-based movement in sync with the physics engine.
        /// </summary>
        private void FixedUpdate()
        {
            _rigidbody.MovePosition(_rigidbody.position + _moveInput * _moveSpeed * Time.fixedDeltaTime);
        }
    }
}