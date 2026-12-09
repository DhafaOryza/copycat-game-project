using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Handles the logic for firing homing missiles toward the mouse cursor.
    /// </summary>
    public class MissileWeapon : PlayerShoot
    {
        [SerializeField] private MissileProjectile _missilePrefab;
        [SerializeField] private float _maxTargetDistance = 12f;

        /// <summary>
        /// Spawns a missile toward the mouse cursor position when the shoot action is pressed.
        /// </summary>
        public override void Fire(InputAction shootAction)
        {
            if (Time.time < _nextFireTime || !shootAction.WasPressedThisFrame()) return;

            _nextFireTime = Time.time + _fireRate;

            if (Mouse.current == null || _missilePrefab == null) return;

            Vector2 mouseScreen = Mouse.current.position.ReadValue();
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = 0f;

            // Clamp target distance
            Vector2 directionToMouse = (Vector2)mouseWorld - (Vector2)_firePoint.position;
            if (directionToMouse.magnitude > _maxTargetDistance)
            {
                mouseWorld = _firePoint.position + (Vector3)(directionToMouse.normalized * _maxTargetDistance);
            }

            // Spawn missile and initialize its target
            MissileProjectile missile = Instantiate(_missilePrefab, _firePoint.position, _firePoint.rotation);
            missile.Initialize(mouseWorld);
        }
    }
}