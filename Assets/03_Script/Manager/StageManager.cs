using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private ScreenFadeController fadeController;

    [Header("Enemy Spawning")]
    [SerializeField] private EnemyAIController enemyPrefab;
    [SerializeField] private Transform enemyContainer;

    [Header("Transition Settings")]
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float stageTransitionDelay = 0.2f;

    public int CurrentStage { get; private set; } = 1;
    public int AliveEnemiesCount { get; private set; } = 0;

    public event Action<int, int> OnStageChanged;       // (stage, aliveEnemies)
    public event Action<int> OnEnemyCountChanged;       // (aliveEnemies)

    private readonly List<EnemyAIController> spawnedEnemies = new List<EnemyAIController>();
    private bool isTransitioning = false;

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
        if (turnManager == null) turnManager = FindFirstObjectByType<TurnManager>();
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerEntity == null && playerMovement != null) playerEntity = playerMovement.GetComponent<PlayerBaseEntity>();
        if (fadeController == null) fadeController = FindFirstObjectByType<ScreenFadeController>();
    }

    private void Start()
    {
        // Mulai permainan pada Stage 1
        CurrentStage = 1;
        StartStage(CurrentStage);
    }

    public void StartStage(int stageNumber)
    {
        CurrentStage = stageNumber;
        ClearOldEnemies();

        // Formula: Stage N = N Enemies
        int enemiesToSpawn = CurrentStage;
        SpawnEnemies(enemiesToSpawn);

        OnStageChanged?.Invoke(CurrentStage, AliveEnemiesCount);
    }

    private void SpawnEnemies(int count)
    {
        if (enemyPrefab == null || gridManager == null || occupancyManager == null) return;

        // 1. Kumpulkan seluruh tile kosong yang valid
        List<GridCoordinate> availableTiles = new List<GridCoordinate>();

        for (int x = 0; x < gridManager.Width; x++)
        {
            for (int y = 0; y < gridManager.Height; y++)
            {
                GridCoordinate coord = new GridCoordinate(x, y);

                // Tidak boleh pada petak Player dan tidak boleh pada petak yang sudah occupied
                if (coord == playerMovement.CurrentCoordinate) continue;
                if (occupancyManager.IsTileOccupied(coord)) continue;

                availableTiles.Add(coord);
            }
        }

        if (availableTiles.Count < count)
        {
            Debug.LogWarning($"[StageManager] Tile kosong tidak mencukupi untuk spawn {count} musuh! Hanya tersedia {availableTiles.Count}.");
            count = availableTiles.Count;
        }

        Transform container = enemyContainer != null ? enemyContainer : transform;
        turnManager.ClearAllEnemies();

        // 2. Acak dan spawn musuh
        for (int i = 0; i < count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, availableTiles.Count);
            GridCoordinate spawnCoord = availableTiles[randomIndex];
            availableTiles.RemoveAt(randomIndex); // Cegah duplicate spawn pada tile yang sama

            Vector3 worldPos = gridManager.GetWorldPosition(spawnCoord);
            EnemyAIController newEnemy = Instantiate(enemyPrefab, worldPos, Quaternion.identity, container);
            newEnemy.SetupSpawn(spawnCoord);

            // Hubungkan dengan TurnManager
            turnManager.RegisterEnemy(newEnemy);

            // Dengarkan kematian musuh
            EnemyBaseEntity enemyEntity = newEnemy.GetComponent<EnemyBaseEntity>();
            if (enemyEntity != null)
            {
                enemyEntity.OnEntityDied += HandleEnemyDied;
            }

            spawnedEnemies.Add(newEnemy);
        }

        AliveEnemiesCount = spawnedEnemies.Count;
    }

    private void HandleEnemyDied(BaseEntity entity)
    {
        entity.OnEntityDied -= HandleEnemyDied;

        AliveEnemiesCount = Mathf.Max(0, AliveEnemiesCount - 1);
        OnEnemyCountChanged?.Invoke(AliveEnemiesCount);

        // Jika seluruh musuh mati dan belum dalam transisi, mulai ke Stage berikutnya
        if (AliveEnemiesCount <= 0 && !isTransitioning)
        {
            StartCoroutine(StageCompletionRoutine());
        }
    }

    private IEnumerator StageCompletionRoutine()
    {
        isTransitioning = true;
        yield return new WaitForSeconds(stageTransitionDelay);
        while (turnManager != null && !turnManager.IsPlayerTurn)
            yield return null;

        if (playerEntity != null && playerEntity.IsDead)
        {
            isTransitioning = false;
            yield break;
        }

        if (playerMovement != null) playerMovement.SetPreviewActive(false);

        if (fadeController != null)
            yield return fadeController.FadeOut(fadeDuration);

        ClearOldEnemies();

        if (playerMovement != null) playerMovement.ResetToStartingPosition();
        if (playerEntity != null)
        {
            playerEntity.RestoreFullHealth();
            playerEntity.RestoreFullMana();
        }

        CurrentStage++;
        SpawnEnemies(CurrentStage);
        OnStageChanged?.Invoke(CurrentStage, AliveEnemiesCount);

        if (fadeController != null)
            yield return fadeController.FadeIn(fadeDuration);

        if (playerMovement != null) playerMovement.SetPreviewActive(true);

        isTransitioning = false;
    }

    private void ClearOldEnemies()
    {
        for (int i = 0; i < spawnedEnemies.Count; i++)
        {
            if (spawnedEnemies[i] != null)
            {
                EnemyBaseEntity enemyEntity = spawnedEnemies[i].GetComponent<EnemyBaseEntity>();
                if (enemyEntity != null)
                {
                    enemyEntity.OnEntityDied -= HandleEnemyDied;
                }
                Destroy(spawnedEnemies[i].gameObject);
            }
        }

        spawnedEnemies.Clear();
        if (turnManager != null) turnManager.ClearAllEnemies();
    }
}