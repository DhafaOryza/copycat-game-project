using LandSword.CoreGame.Interface;
using UnityEngine;

namespace LandSword.CoreGame.entity
{
    /// <summary>
    /// Base class for all living entities (Player, Enemy). Handles health, damage, and physics setup.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EntityBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected float _maxHealth = 100f;
        
        protected float _currentHealth;
        protected Rigidbody2D _rigidbody;

        /// <summary>
        /// Gets the current health of the entity.
        /// </summary>
        public float CurrentHealth => _currentHealth;

        /// <summary>
        /// Gets whether the entity is currently dead.
        /// </summary>
        public bool IsDead => _currentHealth <= 0f;

        /// <summary>
        /// Initializes the physics setup and resets health to max.
        /// </summary>
        protected virtual void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;
            
            _currentHealth = _maxHealth;
        }

        /// <summary>
        /// Applies damage to the entity. Ignores damage if already dead.
        /// </summary>
        /// <param name="amount">The amount of damage to take.</param>
        public virtual void TakeDamage(float amount)
        {
            if (IsDead) return;

            _currentHealth -= amount;
            Debug.Log($"{gameObject.name} took {amount} damage. Health: {_currentHealth}");

            if (_currentHealth <= 0f)
            {
                _currentHealth = 0f;
                Die();
            }
        }

        /// <summary>
        /// Abstract method to handle death logic. Must be implemented by child classes.
        /// </summary>
        protected abstract void Die();
    }
}