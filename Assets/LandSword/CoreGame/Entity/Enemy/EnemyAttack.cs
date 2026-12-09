using LandSword.CoreGame.Interface;
using LandSword.CoreGame.Player;
using UnityEngine;

namespace LandSword.CoreGame.Enemy
{
    /// <summary>
    /// Handles the enemy's hitscan attack against the player.
    /// </summary>
    [RequireComponent(typeof(EnemyEntity))]
    public class EnemyAttack : MonoBehaviour
    {
        [SerializeField] private Transform _firePoint;
        [SerializeField] private LayerMask _playerLayerMask;
        [SerializeField] private float _attackRange = 8f;
        [SerializeField] private float _fireRate = 1.5f;
        [SerializeField] private float _damageAmount = 10f;
        [SerializeField] private BulletTracer _tracerPrefab;

        private float _nextFireTime;
        private EnemyEntity _entity;

        private void Awake()
        {
            _entity = GetComponent<EnemyEntity>();
        }

        private void Update()
        {
            if (_entity == null || _entity.TargetTransform == null || _entity.IsDead || _firePoint == null) return;
            if (Time.time < _nextFireTime) return;

            float distance = Vector2.Distance(transform.position, _entity.TargetTransform.position);
            if (distance <= _attackRange)
            {
                Attack();
            }
        }

        /// <summary>
        /// Executes a raycast toward the player's direction and applies damage.
        /// </summary>
        private void Attack()
        {
            _nextFireTime = Time.time + _fireRate;

            Vector2 shootDirection = _firePoint.right;
            RaycastHit2D hit = Physics2D.Raycast(_firePoint.position, shootDirection, _attackRange, _playerLayerMask);

            Vector3 endPosition = hit.collider != null 
                ? (Vector3)hit.point 
                : _firePoint.position + (Vector3)(shootDirection * _attackRange);

            if (hit.collider != null)
            {
                // IDamageable is implemented in EntityBase, so both Player and Enemy can take damage.
                if (hit.collider.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(_damageAmount);
                }
            }

            if (_tracerPrefab != null)
            {
                BulletTracer tracer = Instantiate(_tracerPrefab);
                tracer.Setup(_firePoint.position, endPosition);
            }
        }
    }
}