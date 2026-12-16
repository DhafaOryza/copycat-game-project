using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[DisallowMultipleComponent]
public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Configuration")]
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackCooldown = 1.8f;
    [SerializeField] private float attackDamage = 15f;

    [Header("Attack Telegraph (Scale Pump)")]
    [Tooltip("Pengali skala saat memompa tenaga.")]
    [SerializeField] private float attackScaleMultiplier = 1.35f;
    [SerializeField] private float scaleUpDuration = 0.15f;
    [Tooltip("Durasi menahan tenaga sebelum memukul.")]
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private float scaleDownDuration = 0.08f;

    [Header("Combat Hit Detection")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float hitRadius = 1.3f;

    [Header("Visual Feedback Colors")]
    [SerializeField] private Color telegraphColor = new Color(1f, 0.4f, 0.4f); // Merah muda ancang-ancang
    [SerializeField] private Color strikeColor = Color.red; // Merah tegas saat hantaman

    private EnemyMovement movement;
    private EnemyEntity enemyEntity;
    private SpriteRenderer visualRenderer;
    private Transform visualTransform;
    private Vector3 initialScale = Vector3.one;
    private Color originalColor = Color.white;

    public bool IsAttacking { get; private set; }
    private float cooldownTimer = 0f;
    private Coroutine attackCoroutine;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        enemyEntity = GetComponent<EnemyEntity>();
        CacheVisual();
    }

    private void CacheVisual()
    {
        if (movement == null) movement = GetComponent<EnemyMovement>();

        if (visualRenderer == null && movement != null)
        {
            visualRenderer = movement.VisualRenderer;
        }

        if (visualRenderer == null)
        {
            visualRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (visualRenderer != null)
        {
            visualTransform = visualRenderer.transform;
            initialScale = visualTransform.localScale;
            originalColor = visualRenderer.color;
        }
    }

    private void Update()
    {
        if (movement == null || movement.IsArriving || (enemyEntity != null && enemyEntity.IsDead))
        {
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (!IsAttacking && cooldownTimer <= 0f && movement.CanMove && movement.HasTarget)
        {
            // Use horizontal distance for side-view melee so jumping over the enemy doesn't break attack logic.
            if (movement.HorizontalDistanceToTarget <= attackRange)
            {
                StartAttack();
            }
        }
    }

    private void StartAttack()
    {
        if (attackCoroutine != null) StopCoroutine(attackCoroutine);
        attackCoroutine = StartCoroutine(ScalePumpAttackRoutine());
    }

    private IEnumerator ScalePumpAttackRoutine()
    {
        IsAttacking = true;
        movement.CanMove = false;
        movement.StopImmediately();

        Vector3 targetPumpScale = initialScale * attackScaleMultiplier;

        // ========================================================
        // 1. SCALE UP (Memompa / Gathering Power)
        // ========================================================
        if (visualRenderer != null) visualRenderer.color = telegraphColor;

        float elapsed = 0f;
        while (elapsed < scaleUpDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / scaleUpDuration;
            if (visualTransform != null)
            {
                visualTransform.localScale = Vector3.Lerp(initialScale, targetPumpScale, t);
            }
            yield return null;
        }

        // ========================================================
        // 2. HOLD SCALE (Menahan Tenaga ~0.5s)
        // ========================================================
        if (visualTransform != null) visualTransform.localScale = targetPumpScale;
        yield return new WaitForSeconds(holdDuration);

        // ========================================================
        // 3. FAST SCALE DOWN & STRIKE MOMENT (Hantaman)
        // ========================================================
        if (visualRenderer != null) visualRenderer.color = strikeColor;

        elapsed = 0f;
        while (elapsed < scaleDownDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / scaleDownDuration;
            if (visualTransform != null)
            {
                visualTransform.localScale = Vector3.Lerp(targetPumpScale, initialScale, t);
            }
            yield return null;
        }

        if (visualTransform != null) visualTransform.localScale = initialScale;

        // EKSEKUSI DAMAGE HANYA DI MOMEN SCALE DOWN INI
        PerformAttackHit();

        yield return new WaitForSeconds(0.08f); // Jeda pemulihan singkat pasca hantaman

        // ========================================================
        // 4. PEMULIHAN KE NORMAL & COOLDOWN
        // ========================================================
        if (visualRenderer != null) visualRenderer.color = originalColor;

        cooldownTimer = attackCooldown;
        if (movement != null && !movement.IsArriving && (enemyEntity == null || !enemyEntity.IsDead))
        {
            movement.CanMove = true;
        }

        IsAttacking = false;
        attackCoroutine = null;
    }

    private void PerformAttackHit()
    {
        if (enemyEntity != null && enemyEntity.IsDead) return;

        Vector2 bodyPos = movement.BodyPosition;
        Vector2 hitCenter = bodyPos + Vector2.right * (movement.FacingDirection * (attackRange * 0.6f));
        Collider2D hit = Physics2D.OverlapCircle(hitCenter, hitRadius, playerLayer);

        if (hit != null)
        {
            BaseEntity playerEntity = hit.GetComponentInParent<BaseEntity>();
            if (playerEntity != null)
            {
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

        // Don't re-enable movement when disabled by death/arrival cleanup.
        if (movement != null && !movement.IsArriving && (enemyEntity == null || !enemyEntity.IsDead))
        {
            movement.CanMove = true;
        }

        if (visualRenderer != null)
        {
            visualRenderer.color = originalColor;
            if (visualTransform != null) visualTransform.localScale = initialScale;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        int dir = movement != null ? movement.FacingDirection : 1;
        Vector2 center = (movement != null ? movement.BodyPosition : (Vector2)transform.position) 
                         + Vector2.right * (dir * (attackRange * 0.6f));
        Gizmos.DrawWireSphere(center, hitRadius);
    }
}