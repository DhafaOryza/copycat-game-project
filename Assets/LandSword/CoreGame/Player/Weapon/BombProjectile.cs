using LandSword.CoreGame.Interface;
using UnityEngine;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Handles the bomb projectile behavior, including the explosion delay and area damage.
    /// </summary>
    public class BombProjectile : MonoBehaviour
    {
        [SerializeField] private float _explosionDelay = 1.5f;
        [SerializeField] private float _explosionRadius = 3f;
        [SerializeField] private float _damageAmount = 50f;
        [SerializeField] private LayerMask _enemyLayerMask;
        [SerializeField] private GameObject _explosionVfxPrefab;

        private float _timer;

        /// <summary>
        /// Updates the timer and triggers the explosion when the delay is reached.
        /// </summary>
        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= _explosionDelay)
            {
                Explode();
            }
        }

        /// <summary>
        /// Performs area damage to all targets within the explosion radius on the enemy layer.
        /// </summary>
        private void Explode()
        {
            // Use OverlapCircleAll with LayerMask for efficient detection
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explosionRadius, _enemyLayerMask);

            foreach (Collider2D hit in hits)
            {
                // Interface-based damage ensures decoupling from specific enemy scripts
                if (hit.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(_damageAmount);
                }
            }

            if (_explosionVfxPrefab != null)
            {
                Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }

        /// <summary>
        /// Draws the explosion radius in the editor for easier tuning.
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _explosionRadius);
        }
    }
}