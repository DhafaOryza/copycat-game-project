using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[DisallowMultipleComponent]
public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Configuration")]
    [Tooltip("Jarak maksimal untuk memicu serangan.")]
    [SerializeField] private float attackRange = 1.6f;

    [Tooltip("Waktu jeda antar serangan (detik).")]
    [SerializeField] private float attackCooldown = 2.0f;

    [Tooltip("Durasi animasi/eksekusi serangan (detik).")]
    [SerializeField] private float attackDuration = 0.35f;

    [Header("Visual Feedback (Temporary)")]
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

        // Cek trigger serangan jika sedang tidak menyerang dan cooldown sudah habis
        if (!IsAttacking && cooldownTimer <= 0f && movement.TargetPlayer != null)
        {
            if (movement.DistanceToPlayer <= attackRange)
            {
                StartAttack();
            }
        }
    }

    private void StartAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }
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

        Debug.Log("[EnemyCombat] Enemy mengeksekusi serangan ke arah Player!");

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
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.8f);
        Transform centerSource = visualTransform != null ? visualTransform : transform;
        Gizmos.DrawWireSphere(centerSource.position, attackRange);
    }
}