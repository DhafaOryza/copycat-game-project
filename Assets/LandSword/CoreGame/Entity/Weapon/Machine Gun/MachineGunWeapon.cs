using UnityEngine;
using UnityEngine.InputSystem;
using LandSword.CoreGame.Interface; // Pastikan namespace interface di-import

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Handles the hitscan shooting logic for the machine gun.
    /// </summary>
    public class MachineGunWeapon : PlayerShoot
    {
        [SerializeField] private BulletTracer _tracerPrefab;
        [SerializeField] private LayerMask _hitLayerMask;
        [SerializeField] private float _maxDistance = 15f;
        [SerializeField] private float _damageAmount = 10f; // TAMBAHKAN INI

        /// <summary>
        /// Fires continuously while the shoot action is held down.
        /// </summary>
        public override void Fire(InputAction shootAction)
        {
            if (Time.time < _nextFireTime || !shootAction.IsPressed()) return;

            _nextFireTime = Time.time + _fireRate;

            Vector2 shootDirection = _firePoint.right;
            RaycastHit2D hit = Physics2D.Raycast(_firePoint.position, shootDirection, _maxDistance, _hitLayerMask);

            Vector3 endPosition;

            if (hit.collider != null)
            {
                endPosition = hit.point;
                
                // --- TAMBAHKAN LOGIKA INI ---
                // Cek apakah objek yang terkena memiliki script yang mengimplementasikan IDamageable
                if (hit.collider.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(_damageAmount);
                }
                // ----------------------------
            }
            else
            {
                endPosition = _firePoint.position + (Vector3)(shootDirection * _maxDistance);
            }

            if (_tracerPrefab != null)
            {
                BulletTracer tracer = Instantiate(_tracerPrefab);
                tracer.Setup(_firePoint.position, endPosition);
            }
        }
    }
}