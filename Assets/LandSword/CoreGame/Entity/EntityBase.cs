using System;
using UnityEngine;
using LandSword.CoreGame.Interface;

namespace LandSword.CoreGame.Entity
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

        // Event yang akan dipanggil setiap kali darah berubah
        public event Action<float, float> OnHealthChanged;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public bool IsDead => _currentHealth <= 0f;

        protected virtual void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;
            
            _currentHealth = _maxHealth;
            
            // Panggil event di awal untuk inisialisasi UI
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public virtual void TakeDamage(float amount)
        {
            if (IsDead) return;

            _currentHealth -= amount;
            Debug.Log($"{gameObject.name} took {amount} damage. Health: {_currentHealth}");

            // Panggil event setiap kali menerima damage
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

            if (_currentHealth <= 0f)
            {
                _currentHealth = 0f;
                Die();
            }
        }

        protected abstract void Die();
    }
}