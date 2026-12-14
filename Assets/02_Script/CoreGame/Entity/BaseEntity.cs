using System;
using UnityEngine;

[DisallowMultipleComponent]
public abstract class BaseEntity : MonoBehaviour
{
    [Header("Entity Health Settings")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;

    [Header("Visual Feedback References (Auto-cached from Visual)")]
    [SerializeField] protected ScaleHitFeedback scaleHitFeedback;
    [SerializeField] protected FlashHit flashHit;
    [SerializeField] protected KnockbackFeedback knockbackFeedback;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead { get; protected set; }

    // Events untuk integrasi sistem lain / UI nantinya
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    protected virtual void Awake() 
    {
        currentHealth = maxHealth;

        if (scaleHitFeedback == null) scaleHitFeedback = GetComponentInChildren<ScaleHitFeedback>();
        if (flashHit == null) flashHit = GetComponentInChildren<FlashHit>();
        if (knockbackFeedback == null) knockbackFeedback = GetComponentInChildren<KnockbackFeedback>();
    }

    public virtual void TakeDamage(float damage, Vector2 damageSourcePosition)
    {
        if (IsDead || damage <= 0) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (flashHit != null)
            flashHit.PlayFlash();
        if (scaleHitFeedback != null)
            scaleHitFeedback.PlayScalePunch();
        if (knockbackFeedback != null)
            knockbackFeedback.ApplyKnockback(damageSourcePosition, OnKnockbackStart, OnKnockbackEnd);

        Debug.Log($"[{gameObject.name}] Terkena Damage: {damage}. Sisa HP: {currentHealth}/{maxHealth}");

        if (currentHealth < 0)
            Die();
    }

    protected abstract void OnKnockbackStart();
    protected abstract void OnKnockbackEnd();
    protected virtual void Die()
    {
        if (IsDead) return;
        IsDead = true;
        OnDeath?.Invoke();
        Debug.Log($"[{gameObject.name}] Telah Mati!");
    }
}