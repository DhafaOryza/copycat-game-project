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
    private SpriteRenderer visualRenderer;
    private Collider2D bodyCollider;

    protected override void Awake()
    {
        base.Awake();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCombat = GetComponent<EnemyCombat>();
        visualRenderer = GetComponentInChildren<SpriteRenderer>();
        bodyCollider = GetComponentInChildren<Collider2D>();
    }

    protected override void OnKnockbackStart()
    {
        if (enemyMovement != null) enemyMovement.CanMove = false;
    }

    protected override void OnKnockbackEnd()
    {
        if (!IsDead && enemyMovement != null) enemyMovement.CanMove = true;
    }

    protected override void Die()
    {
        base.Die();
        if (enemyMovement != null)
        {
            enemyMovement.CanMove = false;
            enemyMovement.StopImmediately();
            enemyMovement.enabled = false;
        }
        if (enemyCombat != null) enemyCombat.enabled = false;

        if (bodyCollider != null) bodyCollider.enabled = false;
        if (bodyRigidbody != null) bodyRigidbody.simulated = false;
        StartCoroutine(DestroyBlinkRoutine());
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
        }
        Destroy(gameObject);
    }
}