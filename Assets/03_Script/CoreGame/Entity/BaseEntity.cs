
using System;
using UnityEngine;

public abstract class BaseEntity : MonoBehaviour
{
    [Header("Entity Configuration")]
    [SerializeField] private BaseEntityDataSO entityData;

    // Runtime data - these values do not modify the ScriptableObject.
    public float currentHealth;
    private float maxHealth;
    private bool isDead;

    public BaseEntityDataSO EntityData => entityData;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public event Action<float, float> OnHealthChanged;
    public event Action<BaseEntity> OnEntityDied;
    public event Action<float> OnDamageTaken;

    protected virtual void Awake()
    {
        Initialize();
    }

    protected virtual void Initialize()
    {
        if (entityData == null)
        {
            Debug.LogError(
                $"{name}: Entity Data is not assigned!",
                this
            );

            enabled = false;
            return;
        }

        maxHealth = entityData.MaxHealth;
        currentHealth = maxHealth;
        isDead = false;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth - damage,
            0f,
            maxHealth
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamageTaken?.Invoke(damage);

        Debug.Log(
            $"{entityData.EntityName} received {damage} damage. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log($"{entityData.EntityName} has died.", this);

        OnEntityDied?.Invoke(this);
    }

    public virtual void RestoreFullHealth()
    {
        if (isDead) return;

        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
