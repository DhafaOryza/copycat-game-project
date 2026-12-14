using System;
using UnityEngine;

[DisallowMultipleComponent]
public abstract class BaseEntity : MonoBehaviour
{
    [Header("Entity Health Settings")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;

    [Header("Physical Body Reference (Auto-cached from Visual)")]
    [SerializeField] protected Rigidbody2D bodyRigidbody;

    [Header("Visual Feedback References (Auto-cached from Visual)")]
    [SerializeField] protected ScaleHitFeedback scaleHitFeedback;
    [SerializeField] protected FlashHit flashHit;
    [SerializeField] protected KnockbackFeedback knockbackFeedback;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead { get; protected set; }

    // Properti posisi fisik aktual
    public Rigidbody2D BodyRigidbody => bodyRigidbody;
    public Vector2 BodyPosition => bodyRigidbody != null ? bodyRigidbody.position : (Vector2)transform.position;

    // Events
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;

        // Cache Rigidbody dari child Visual
        if (bodyRigidbody == null) bodyRigidbody = GetComponentInChildren<Rigidbody2D>();

        // Cache komponen feedback dari child Visual
        if (scaleHitFeedback == null) scaleHitFeedback = GetComponentInChildren<ScaleHitFeedback>();
        if (flashHit == null) flashHit = GetComponentInChildren<FlashHit>();
        if (knockbackFeedback == null) knockbackFeedback = GetComponentInChildren<KnockbackFeedback>();
    }

    public virtual void TakeDamage(float damage, Vector2 damageSourcePosition)
    {
        if (IsDead || damage <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (flashHit != null) flashHit.PlayFlash();
        if (scaleHitFeedback != null) scaleHitFeedback.PlayScalePunch();
        if (knockbackFeedback != null)
        {
            knockbackFeedback.ApplyKnockback(damageSourcePosition, OnKnockbackStart, OnKnockbackEnd);
        }

        Debug.Log($"[{gameObject.name}] Terkena Damage: {damage}. Sisa HP: {currentHealth}/{maxHealth}");
        if (currentHealth <= 0f)
        {
            Die();
        }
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