using UnityEngine;
using System.Collections;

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
    protected override void OnKnockbackEnd()
    {
        if (enemyMovement != null) enemyMovement.enabled = true;
    }

    protected override void OnKnockbackStart()
    {
        if (enemyMovement != null) enemyMovement.enabled = false;
    }

    protected override void Die()
    {
        base.Die();

        if (enemyMovement != null) enemyMovement.enabled = false;
        if (enemyCombat) enemyCombat.enabled = false;

        StartCoroutine(DestroySequence());
    }

    private IEnumerator DestroySequence()
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(gameObject);
    }
}