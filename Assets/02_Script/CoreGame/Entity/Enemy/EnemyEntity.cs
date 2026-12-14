using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyEntity : BaseEntity
{
    private EnemyMovement enemyMovement;
    private EnemyCombat enemyCombat;

    protected override void Awake()
    {
        base.Awake();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCombat = GetComponent<EnemyCombat>();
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
            enemyMovement.enabled = false;
        }
        if (enemyCombat != null) enemyCombat.enabled = false;

        StartCoroutine(DestroySequence());
    }

    private IEnumerator DestroySequence()
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(gameObject);
    }
}