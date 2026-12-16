using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyEntity : BaseEntity
{
    [Header("Death Animation Settings")]
    [SerializeField] private int blinkCount = 5;
    [SerializeField] private float blinkInterval = 0.07f;
    [SerializeField] private Color deathBlinkFlashColor = Color.white;

    private EnemyMovement enemyMovement;
    private EnemyCombat enemyCombat;
    private EnemySpawnArrival spawnArrival;
    private SpriteRenderer visualRenderer;
    private Collider2D[] bodyColliders;
    private Coroutine deathRoutine;

    protected override void Awake()
    {
        base.Awake();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCombat = GetComponent<EnemyCombat>();
        spawnArrival = GetComponent<EnemySpawnArrival>();
        visualRenderer = GetComponentInChildren<SpriteRenderer>();
        bodyColliders = GetComponentsInChildren<Collider2D>(true);
    }

    protected override void OnKnockbackStart()
    {
        if (enemyMovement != null) enemyMovement.CanMove = false;
    }

    protected override void OnKnockbackEnd()
    {
        if (!IsDead && enemyMovement != null && !enemyMovement.IsArriving && (enemyCombat == null || !enemyCombat.IsAttacking))
        {
            enemyMovement.CanMove = true;
        }
    }

    protected override void Die()
    {
        if (IsDead) return;
        base.Die();

        if (spawnArrival != null)
        {
            spawnArrival.StopAllCoroutines();
        }

        if (enemyMovement != null)
        {
            enemyMovement.CanMove = false;
            enemyMovement.StopImmediately();
            enemyMovement.enabled = false;
        }

        if (enemyCombat != null)
        {
            enemyCombat.StopAllCoroutines();
            enemyCombat.enabled = false;
        }

        if (bodyColliders != null)
        {
            for (int i = 0; i < bodyColliders.Length; i++)
            {
                if (bodyColliders[i] != null) bodyColliders[i].enabled = false;
            }
        }

        if (bodyRigidbody != null)
        {
#if UNITY_6000_0_OR_NEWER
            bodyRigidbody.linearVelocity = Vector2.zero;
#else
            bodyRigidbody.velocity = Vector2.zero;
#endif
            bodyRigidbody.simulated = false;
        }

        if (deathRoutine == null)
        {
            deathRoutine = StartCoroutine(DestroyBlinkRoutine());
        }
    }

    private IEnumerator DestroyBlinkRoutine()
    {
        if (visualRenderer != null)
        {
            Color defaultColor = visualRenderer.color;

            for (int i = 0; i < blinkCount; i++)
            {
                visualRenderer.color = deathBlinkFlashColor;
                yield return new WaitForSeconds(blinkInterval);
                visualRenderer.color = new Color(defaultColor.r, defaultColor.g, defaultColor.b, 0.2f);
                yield return new WaitForSeconds(blinkInterval);
            }

            visualRenderer.color = defaultColor;
        }

        Destroy(gameObject);
    }
}