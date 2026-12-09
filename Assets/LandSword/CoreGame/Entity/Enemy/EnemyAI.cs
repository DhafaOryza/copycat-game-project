using UnityEngine;

namespace LandSword.CoreGame.Enemy
{
    /// <summary>
    /// Handles enemy movement toward the player and rotates the aim pivot to face the player.
    /// </summary>
    [RequireComponent(typeof(EnemyEntity))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private Transform _aimPivot;
        [SerializeField] private float _moveSpeed = 3f;
        [SerializeField] private float _stopDistance = 4f;
        [SerializeField] private float _rotationSpeed = 10f;

        private EnemyEntity _entity;
        private Rigidbody2D _rigidbody;
        private Vector2 _moveDirection;

        /// <summary>
        /// Caches the EnemyEntity and Rigidbody2D components.
        /// </summary>
        private void Awake()
        {
            _entity = GetComponent<EnemyEntity>();
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        /// <summary>
        /// Updates movement and rotation logic each frame based on the player's target transform.
        /// </summary>
        private void Update()
        {
            if (_entity == null || _entity.TargetTransform == null || _entity.IsDead) return;

            Vector2 directionToPlayer = (Vector2)_entity.TargetTransform.position - (Vector2)transform.position;
            float distance = directionToPlayer.magnitude;

            // Handle Rotation (Aim Pivot faces the player)
            if (_aimPivot != null && directionToPlayer.sqrMagnitude > 0.001f)
            {
                float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
                _aimPivot.rotation = Quaternion.Slerp(_aimPivot.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }

            // Handle Movement (Move towards player until stop distance is reached)
            if (distance > _stopDistance)
            {
                _moveDirection = directionToPlayer.normalized;
            }
            else
            {
                _moveDirection = Vector2.zero;
            }
        }

        /// <summary>
        /// Applies physics-based movement in FixedUpdate.
        /// </summary>
        private void FixedUpdate()
        {
            if (_entity == null || _entity.IsDead) return;
            if (_moveDirection == Vector2.zero) return;
            
            _rigidbody.MovePosition(_rigidbody.position + _moveDirection * _moveSpeed * Time.fixedDeltaTime);
        }
    }
}