using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Handles the logic for throwing bombs toward the mouse cursor.
    /// </summary>
    public class BombWeapon : PlayerShoot
    {
        [SerializeField] private BombProjectile _bombPrefab;
        [SerializeField] private float _maxThrowDistance = 10f;

        /// <summary>
        /// Spawns a bomb at the mouse cursor position when the shoot action is pressed.
        /// </summary>
        public override void Fire(InputAction shootAction)
        {
            if (Time.time < _nextFireTime || !shootAction.WasPressedThisFrame()) return;

            _nextFireTime = Time.time + _fireRate;

            if (Mouse.current == null || _bombPrefab == null) return;

            Vector2 mouseScreen = Mouse.current.position.ReadValue();
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = 0f;

            Vector2 directionToMouse = (Vector2)mouseWorld - (Vector2)_firePoint.position;
            if (directionToMouse.magnitude > _maxThrowDistance)
            {
                mouseWorld = _firePoint.position + (Vector3)(directionToMouse.normalized * _maxThrowDistance);
            }

            Instantiate(_bombPrefab, mouseWorld, Quaternion.identity);
        }
    }
}