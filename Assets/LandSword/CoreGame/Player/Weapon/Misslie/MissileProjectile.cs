using LandSword.CoreGame.Interface;
using UnityEngine;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Handles the physical movement, collision, and area damage explosion of a missile.
    /// </summary>
    public class MissileProjectile : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float _arrivalThreshold = 0.2f;

        [Header("Damage Settings")]
        [SerializeField] private float _explosionRadius = 2.5f;
        [SerializeField] private float _damageAmount = 75f;
        [SerializeField] private LayerMask _enemyLayerMask;
        [SerializeField] private LayerMask _obstacleLayerMask;
        [SerializeField] private GameObject _explosionVfxPrefab;

        private Vector3 _targetPosition;
        private bool _isInitialized;

        /// <summary>
        /// Sets the destination for the missile.
        /// </summary>
        /// <param name="targetPosition">The world position to fly towards.</param>
        public void Initialize(Vector3 targetPosition)
        {
            _targetPosition = targetPosition;
            _isInitialized = true;
        }

        /// <summary>
        /// Moves the missile towards the target, rotates its visual, and checks for arrival.
        /// </summary>
        private void Update()
        {
            if (!_isInitialized) return;

            // Move towards target
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _moveSpeed * Time.deltaTime);

            // Rotate towards movement direction (assuming sprite faces up by default)
            Vector2 moveDirection = _targetPosition - transform.position;
            if (moveDirection.sqrMagnitude > 0.001f)
            {
                float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }

            // Check if reached destination
            if (Vector3.Distance(transform.position, _targetPosition) <= _arrivalThreshold)
            {
                Explode();
            }
        }

        /// <summary>
        /// Triggers the explosion when the missile collides with obstacles.
        /// </summary>
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Check if the collided object is in the obstacle layer mask
            if (((1 << collision.gameObject.layer) & _obstacleLayerMask) != 0)
            {
                Explode();
            }
        }

        /// <summary>
        /// Performs area damage to enemies and spawns visual effects.
        /// </summary>
        private void Explode()
        {
            // Apply Area Damage using LayerMask
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explosionRadius, _enemyLayerMask);

            foreach (Collider2D hit in hits)
            {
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
        /// Draws the explosion radius and target line in the editor.
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _explosionRadius);
        }
    }
}