using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Player Reference (No Tags Needed)")]
    [Tooltip("Tarik GameObject Player ke slot ini.")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private BaseEntity playerEntity;

    [Header("Enemy Prefab")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Wave Balancing")]
    [SerializeField] private int initialEnemyCount = 3;
    [SerializeField] private int enemyCountIncrease = 2;
    [SerializeField] private float interWaveDelay = 2.5f;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDistanceX = 14f;
    [SerializeField] private float spawnHeightY = 5f;
    [SerializeField] private float safeLandingRadius = 4f;

    public int CurrentWave { get; private set; } = 0;
    public int RemainingEnemies { get; private set; } = 0;
    public bool IsWaveInProgress { get; private set; } = false;

    public Transform PlayerTransform => playerTransform;
    public BaseEntity PlayerEntity => playerEntity;

    // Events untuk UI
    public event Action<int, int> OnWaveStarted;
    public event Action<int> OnEnemyCountChanged;
    public event Action<int> OnWaveCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Auto-resolve jika salah satu referensi Player lupa diisi di Inspector
        if (playerTransform != null && playerEntity == null)
        {
            playerEntity = playerTransform.GetComponent<BaseEntity>();
        }
        else if (playerEntity != null && playerTransform == null)
        {
            playerTransform = playerEntity.transform;
        }
    }

    private void Start()
    {
        StartCoroutine(StartFirstWaveRoutine());
    }

    private IEnumerator StartFirstWaveRoutine()
    {
        yield return new WaitForSeconds(1.0f);
        StartNextWave();
    }

    public void StartNextWave()
    {
        CurrentWave++;
        int enemiesToSpawn = initialEnemyCount + (CurrentWave - 1) * enemyCountIncrease;
        RemainingEnemies = enemiesToSpawn;
        IsWaveInProgress = true;

        OnWaveStarted?.Invoke(CurrentWave, RemainingEnemies);
        OnEnemyCountChanged?.Invoke(RemainingEnemies);

        StartCoroutine(SpawnWaveEnemiesRoutine(enemiesToSpawn));
    }

    private IEnumerator SpawnWaveEnemiesRoutine(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnSingleEnemy();
            yield return new WaitForSeconds(0.35f);
        }
    }

    private void SpawnSingleEnemy()
    {
        if (enemyPrefab == null) return;

        ResolvePlayerReferences();

        Transform targetTransform = GetPlayerTargetTransform();
        Vector2 playerPos = GetPlayerBodyPosition();

        // Posisi spawn acak dari sisi kiri/kanan arena
        float side = UnityEngine.Random.value > 0.5f ? 1f : -1f;
        Vector2 spawnPos = new Vector2(playerPos.x + (side * spawnDistanceX), playerPos.y + spawnHeightY);

        // Titik pendaratan aman
        float landOffsetX = (UnityEngine.Random.value > 0.5f ? 1f : -1f) * UnityEngine.Random.Range(2.5f, safeLandingRadius);
        Vector2 targetLandPos = new Vector2(playerPos.x + landOffsetX, playerPos.y);

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        // SUNTIKKAN TARGET KE ENEMY MOVEMENT (Target Dependency Injection)
        EnemyMovement movement = enemyObj.GetComponent<EnemyMovement>();
        if (movement != null && targetTransform != null)
        {
            movement.SetTarget(targetTransform);
        }

        // Sambungkan Event Kematian untuk perhitungan Wave
        BaseEntity entity = enemyObj.GetComponent<BaseEntity>();
        if (entity != null)
        {
            entity.OnDeath += HandleEnemyDeath;
        }

        // Jalankan Animasi Kedatangan (Arrival)
        EnemySpawnArrival arrival = enemyObj.GetComponent<EnemySpawnArrival>();
        if (arrival == null) arrival = enemyObj.AddComponent<EnemySpawnArrival>();
        arrival.PlayArrival(spawnPos, targetLandPos);
    }

    private void ResolvePlayerReferences()
    {
        if (playerEntity == null && playerTransform != null)
        {
            playerEntity = playerTransform.GetComponent<BaseEntity>() ?? playerTransform.GetComponentInChildren<BaseEntity>();
        }

        if (playerTransform == null && playerEntity != null)
        {
            playerTransform = playerEntity.transform;
        }
    }

    private Transform GetPlayerTargetTransform()
    {
        if (playerEntity != null)
        {
            if (playerEntity.BodyRigidbody != null)
            {
                return playerEntity.BodyRigidbody.transform;
            }

            return playerEntity.transform;
        }

        if (playerTransform != null)
        {
            Rigidbody2D rb = playerTransform.GetComponentInChildren<Rigidbody2D>();
            if (rb != null) return rb.transform;
            return playerTransform;
        }

        return null;
    }

    private Vector2 GetPlayerBodyPosition()
    {
        if (playerEntity != null)
        {
            return playerEntity.BodyPosition;
        }

        Transform target = GetPlayerTargetTransform();
        if (target != null)
        {
            return target.position;
        }

        return Vector2.zero;
    }

    private void HandleEnemyDeath()
    {
        RemainingEnemies = Mathf.Max(0, RemainingEnemies - 1);
        OnEnemyCountChanged?.Invoke(RemainingEnemies);

        if (RemainingEnemies <= 0 && IsWaveInProgress)
        {
            IsWaveInProgress = false;
            OnWaveCompleted?.Invoke(CurrentWave);
            StartCoroutine(InterWaveRoutine());
        }
    }

    private IEnumerator InterWaveRoutine()
    {
        yield return new WaitForSeconds(interWaveDelay);
        StartNextWave();
    }
}