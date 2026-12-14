using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[DisallowMultipleComponent]
public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Configuration")]
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackCooldown = 2.0f;
    [SerializeField] private float attackDuration = 0.35f;
    [SerializeField] private float attackDamage = 15f;

    [Header("Combat Hit Detection")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float hitRadius = 1.2f;

    [Header("Visual Feedback (Telegraph)")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private Vector3 attackScalePunch = new Vector3(1.2f, 0.85f, 1f);

    private EnemyMovement movement;
    private SpriteRenderer visualRenderer;
    private Transform visualTransform;

    public bool IsAttacking { get; private set; }
    private float cooldownTimer = 0f;
    private Coroutine attackCoroutine;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
    }

    private void Start()
    {
        visualRenderer = movement.VisualRenderer;
        if (visualRenderer != null)
        {
            visualTransform = visualRenderer.transform;
            visualRenderer.color = normalColor;
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (!IsAttacking && cooldownTimer <= 0f && movement.HasTarget)
        {
            if (movement.DistanceToTarget <= attackRange)
            {
                StartAttack();
            }
        }
    }

    private void StartAttack()
    {
        if (attackCoroutine != null) StopCoroutine(attackCoroutine);
        attackCoroutine = StartCoroutine(ExecuteAttackRoutine());
    }

    private IEnumerator ExecuteAttackRoutine()
    {
        IsAttacking = true;
        movement.CanMove = false;
        movement.StopImmediately();

        cooldownTimer = attackCooldown;

        if (visualRenderer != null)
        {
            visualRenderer.color = attackColor;
            if (visualTransform != null) visualTransform.localScale = attackScalePunch;
        }

        // Jalankan Hit Check menggunakan posisi aktual fisik
        PerformAttackHit();

        yield return new WaitForSeconds(attackDuration);

        if (visualRenderer != null)
        {
            visualRenderer.color = normalColor;
            if (visualTransform != null) visualTransform.localScale = Vector3.one;
        }

        movement.CanMove = true;
        IsAttacking = false;
        attackCoroutine = null;
    }

    private void PerformAttackHit()
    {
        Vector2 bodyPos = movement.BodyPosition;
        Vector2 hitCenter = bodyPos + Vector2.right * (movement.FacingDirection * (attackRange * 0.7f));
        Collider2D hit = Physics2D.OverlapCircle(hitCenter, hitRadius, playerLayer);

        if (hit != null)
        {
            BaseEntity playerEntity = hit.GetComponentInParent<BaseEntity>();
            if (playerEntity != null)
            {
                // Kirim bodyPos Enemy sebagai damageSourcePosition
                playerEntity.TakeDamage(attackDamage, bodyPos);
            }
        }
    }

    private void OnDisable()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        IsAttacking = false;
        if (movement != null) movement.CanMove = true;

        if (visualRenderer != null)
        {
            visualRenderer.color = normalColor;
            if (visualTransform != null) visualTransform.localScale = Vector3.one;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        int dir = movement != null ? movement.FacingDirection : 1;
        Vector2 center = (movement != null ? movement.BodyPosition : (Vector2)transform.position) 
                         + Vector2.right * (dir * (attackRange * 0.7f));
        Gizmos.DrawWireSphere(center, hitRadius);
    }
}