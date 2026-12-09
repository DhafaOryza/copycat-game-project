using System;
using UnityEngine;

public class EnemyBaseEntity : BaseEntity
{
    public enum EnemyState
    {
        Wandering,
        Chasing,
        Dead
    }

    [Header("Enemy State")]
    [SerializeField] private EnemyState currentState = EnemyState.Wandering;

    public EnemyState CurrentState => currentState;
    public EnemyEntityDataSO EnemyData => EntityData as EnemyEntityDataSO;

    public event Action<EnemyState> OnStateChanged;

    protected override void Initialize()
    {
        base.Initialize();
        if (!enabled) return;

        if (EnemyData == null)
        {
            Debug.LogError($"{name}: EntityData bukan bertipe EnemyEntityDataSO!", this);
            enabled = false;
            return;
        }

        SetState(EnemyState.Wandering);
    }

    public void SetState(EnemyState newState)
    {
        if (currentState == EnemyState.Dead) return;
        if (currentState == newState) return;

        currentState = newState;
        OnStateChanged?.Invoke(currentState);
    }

    protected override void Die()
    {
        base.Die();
        SetState(EnemyState.Dead);
    }
}