using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TurnState
{
    PlayerTurn,
    EnemyTurn,
    GameOver
}

public class TurnManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerBaseEntity playerEntity;

    [Header("Enemies in Scene")]
    [Tooltip("Daftar musuh aktif. Dapat diisi via Inspector atau register otomatis.")]
    [SerializeField] private List<EnemyAIController> enemies = new List<EnemyAIController>();

    [Header("Turn Timing")]
    [Tooltip("Jeda waktu antar-langkah musuh agar pergerakan terlihat jelas dan berurutan.")]
    [Min(0f)]
    [SerializeField] private float delayBetweenEnemies = 0.15f;

    public TurnState CurrentState { get; private set; } = TurnState.PlayerTurn;
    public bool IsPlayerTurn => CurrentState == TurnState.PlayerTurn;

    public event Action<TurnState> OnTurnStateChanged;

    private Coroutine enemyTurnCoroutine;

    private void Awake()
    {
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerEntity == null && playerMovement != null) playerEntity = playerMovement.GetComponent<PlayerBaseEntity>();
    }

    private void OnEnable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnPlayerMoved += HandlePlayerMoved;
        }

        if (playerEntity != null)
        {
            playerEntity.OnEntityDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnPlayerMoved -= HandlePlayerMoved;
        }

        if (playerEntity != null)
        {
            playerEntity.OnEntityDied -= HandlePlayerDied;
        }

        if (enemyTurnCoroutine != null)
        {
            StopCoroutine(enemyTurnCoroutine);
            enemyTurnCoroutine = null;
        }
    }

    private void Start()
    {
        SetState(TurnState.PlayerTurn);
    }

    /// <summary>
    /// Dipicu setelah Player berhasil berpindah satu petak.
    /// </summary>
    private void HandlePlayerMoved(GridCoordinate previousCoord, GridCoordinate newCoord)
    {
        if (CurrentState != TurnState.PlayerTurn) return;

        // Jika player ternyata mati karena sesuatu setelah bergerak, jangan jalankan turn musuh
        if (playerEntity != null && playerEntity.IsDead)
        {
            SetState(TurnState.GameOver);
            return;
        }

        // Mulai fase Enemy Turn
        SetState(TurnState.EnemyTurn);
        enemyTurnCoroutine = StartCoroutine(ExecuteEnemyTurnsCoroutine(newCoord));
    }

    /// <summary>
    /// Menjalankan giliran seluruh musuh secara berurutan dan menunggu giliran sebelumnya selesai.
    /// </summary>
    private IEnumerator ExecuteEnemyTurnsCoroutine(GridCoordinate playerCoordinate)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            EnemyAIController enemy = enemies[i];
            if (enemy == null) continue;
            if (!enemy.gameObject.activeInHierarchy) continue;
            EnemyBaseEntity enemyBase = enemy.GetComponent<EnemyBaseEntity>();
            if (enemyBase != null && enemyBase.IsDead) continue;
            enemy.TakeTurn(playerCoordinate);
            if (delayBetweenEnemies > 0f)
                yield return new WaitForSeconds(delayBetweenEnemies);
        }

        enemyTurnCoroutine = null;

        if (playerEntity != null && playerEntity.IsDead)
            SetState(TurnState.GameOver);
        else
            SetState(TurnState.PlayerTurn);
    }

    private void HandlePlayerDied(BaseEntity entity)
    {
        if (enemyTurnCoroutine != null)
        {
            StopCoroutine(enemyTurnCoroutine);
            enemyTurnCoroutine = null;
        }

        SetState(TurnState.GameOver);
    }

    private void SetState(TurnState newState)
    {
        CurrentState = newState;
        OnTurnStateChanged?.Invoke(CurrentState);
    }

    public void RegisterEnemy(EnemyAIController enemy)
    {
        if (enemy != null && !enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }

    public void UnregisterEnemy(EnemyAIController enemy)
    {
        if (enemy != null)
        {
            enemies.Remove(enemy);
        }
    }
}