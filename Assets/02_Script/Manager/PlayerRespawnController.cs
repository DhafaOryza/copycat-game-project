using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur proses freeze, respawn, full puzzle reset, dan reset status trap.
/// </summary>
public class PlayerRespawnController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MoveCounter moveCounter;
    [SerializeField] private PlayerSpawnManager spawnManager;
    [SerializeField] private PuzzleObjectResetManager resetManager;
    [SerializeField] private TrapManager trapManager;
    [SerializeField] private GoalSystem goalSystem;

    [Header("Respawn Settings")]
    [SerializeField] private float resetDelay = 0.6f;

    private bool isRespawning = false;
    public bool IsRespawning => isRespawning;

    private void Start()
    {
        EnsureDependencies();
        SubscribeEvents();
    }

    private void OnEnable()
    {
        EnsureDependencies();
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (moveCounter == null) moveCounter = GameManager.Instance.MoveCounter;
            if (spawnManager == null) spawnManager = GameManager.Instance.SpawnManager;
            if (resetManager == null) resetManager = GameManager.Instance.ResetManager;
            if (trapManager == null) trapManager = GameManager.Instance.TrapManager;
            if (goalSystem == null) goalSystem = GameManager.Instance.GoalSystem;
        }

        if (playerMovement == null) playerMovement = FindAnyObjectByType<PlayerMovement>();
    }

    private void SubscribeEvents()
    {
        if (moveCounter != null)
        {
            moveCounter.OnMoveLimitReached -= HandleMoveLimitReached;
            moveCounter.OnMoveLimitReached += HandleMoveLimitReached;
        }
    }

    private void UnsubscribeEvents()
    {
        if (moveCounter != null)
        {
            moveCounter.OnMoveLimitReached -= HandleMoveLimitReached;
        }
    }

    private void HandleMoveLimitReached()
    {
        // Jika level sudah berhasil diselesaikan, jangan lakukan respawn/reset
        if (goalSystem != null && goalSystem.IsLevelCompleted) return;

        if (isRespawning) return;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        if (playerMovement != null)
        {
            playerMovement.SetInputEnabled(false);
        }

        yield return new WaitForSeconds(resetDelay);

        // 1. Kembalikan Player ke Spawn Point
        if (spawnManager != null && playerMovement != null)
        {
            Vector3 spawnWorldPos = spawnManager.GetInitialSpawnWorldPosition();
            playerMovement.TeleportTo(spawnWorldPos);
        }

        // 2. Reset semua Puzzle Object (Rock & Bone)
        if (resetManager != null)
        {
            resetManager.ResetAllObjects();
        }

        // 3. Reset Trap ke status awal
        if (trapManager != null)
        {
            trapManager.ResetTraps();
        }

        // 4. Perbarui validasi kandidat Goal
        if (goalSystem != null)
        {
            goalSystem.UpdateValidGoalCells();
        }

        // 5. Reset Move Counter
        if (moveCounter != null)
        {
            moveCounter.ResetCounter();
        }

        // 6. Kembalikan kontrol Player
        if (playerMovement != null)
        {
            playerMovement.SetInputEnabled(true);
        }

        isRespawning = false;
    }
}