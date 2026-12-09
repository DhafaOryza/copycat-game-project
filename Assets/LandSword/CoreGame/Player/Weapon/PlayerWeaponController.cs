using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Manages weapon switching via keyboard and mouse scroll, and routes shooting input to the active weapon.
    /// </summary>
    public class PlayerWeaponController : MonoBehaviour
    {
        [SerializeField] private PlayerShoot[] _weapons;
        
        private InputAction _shootAction;
        private InputAction _weapon1Action;
        private InputAction _weapon2Action;
        private InputAction _weapon3Action;
        private InputAction _scrollAction;

        private int _currentWeaponIndex;

        /// <summary>
        /// Initializes input actions and validates the weapons array.
        /// </summary>
        private void Awake()
        {
            _shootAction = new InputAction("Shoot", InputActionType.Button, "<Mouse>/leftButton");
            
            _weapon1Action = new InputAction("Weapon1", InputActionType.Button, "<Keyboard>/1");
            _weapon2Action = new InputAction("Weapon2", InputActionType.Button, "<Keyboard>/2");
            _weapon3Action = new InputAction("Weapon3", InputActionType.Button, "<Keyboard>/3");
            
            _scrollAction = new InputAction("Scroll", InputActionType.Value, "<Mouse>/scroll/y");

            if (_weapons.Length == 0)
            {
                Debug.LogWarning("No weapons assigned to PlayerWeaponController.", this);
            }
        }

        private void OnEnable()
        {
            _shootAction.Enable();
            _weapon1Action.Enable();
            _weapon2Action.Enable();
            _weapon3Action.Enable();
            _scrollAction.Enable();
        }

        private void OnDisable()
        {
            _shootAction.Disable();
            _weapon1Action.Disable();
            _weapon2Action.Disable();
            _weapon3Action.Disable();
            _scrollAction.Disable();
        }

        /// <summary>
        /// Processes weapon switching and triggers the active weapon's firing logic.
        /// </summary>
        private void Update()
        {
            HandleWeaponSwitch();
            FireActiveWeapon();
        }

        /// <summary>
        /// Handles input for number keys and mouse scroll to switch active weapons.
        /// </summary>
        private void HandleWeaponSwitch()
        {
            if (_weapon1Action.WasPressedThisFrame()) SetWeapon(0);
            if (_weapon2Action.WasPressedThisFrame()) SetWeapon(1);
            if (_weapon3Action.WasPressedThisFrame()) SetWeapon(2);

            float scrollValue = _scrollAction.ReadValue<float>();
            if (scrollValue > 0.1f) CycleWeapon(1);
            else if (scrollValue < -0.1f) CycleWeapon(-1);
        }

        /// <summary>
        /// Sets the active weapon based on the index.
        /// </summary>
        private void SetWeapon(int index)
        {
            if (index >= 0 && index < _weapons.Length)
            {
                _currentWeaponIndex = index;
            }
        }

        /// <summary>
        /// Cycles the active weapon index forward or backward.
        /// </summary>
        private void CycleWeapon(int direction)
        {
            _currentWeaponIndex = (_currentWeaponIndex + direction + _weapons.Length) % _weapons.Length;
        }

        /// <summary>
        /// Calls the Fire method on the currently active weapon component.
        /// </summary>
        private void FireActiveWeapon()
        {
            if (_weapons.Length == 0) return;
            
            // Polymorphism: Calls the correct overridden Fire() method based on the active weapon
            _weapons[_currentWeaponIndex].Fire(_shootAction);
        }
    }
}