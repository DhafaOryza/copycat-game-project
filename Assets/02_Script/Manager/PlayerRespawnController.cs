using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur sequence freeze, pemindahan Player ke spawn point,
/// pemulihan seluruh objek puzzle ke kondisi awal, dan reset MoveCounter.
/// </summary>
public class PlayerRespawnController : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("Referensi ke PlayerMovement. Jika kosong, akan mencari di scene.")]
    [SerializeField] private PlayerMovement playerMovement;

    [Tooltip("Referensi ke MoveCounter. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private MoveCounter moveCounter;

    [Tooltip("Referensi ke PlayerSpawnManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private PlayerSpawnManager spawnManager;

    [Tooltip("Referensi ke PuzzleObjectResetManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private PuzzleObjectResetManager resetManager;

    [Header("Respawn Settings")]
    [Tooltip("Jeda waktu (detik) saat Player freeze sebelum seluruh level di-reset.")]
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
        }

        if (playerMovement == null)
            playerMovement = FindAnyObjectByType<PlayerMovement>();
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
            moveCounter.OnMoveLimitReached -= HandleMoveLimitReached;
    }

    private void HandleMoveLimitReached()
    {
        if (isRespawning) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        if (playerMovement != null) 
            playerMovement.SetInputEnabled(false);

        yield return new WaitForSeconds(resetDelay);

        if (spawnManager != null && playerMovement != null)
        {
            Vector3 spawnWorldPos = spawnManager.GetInitialSpawnWorldPosition();
            playerMovement.TeleportTo(spawnWorldPos);
        }

        if (resetManager != null) resetManager.ResetAllObjects();
        if (moveCounter != null) moveCounter.ResetCounter();
        if (playerMovement != null) playerMovement.SetInputEnabled(true);

        isRespawning = false;
    }
}