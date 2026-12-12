using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur proses freeze, delay, teleport, dan reset counter saat batas langkah habis.
/// </summary>
public class PlayerRespawnController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MoveCounter moveCounter;
    [SerializeField] private PlayerSpawnManager spawnManager;

    [Header("Respawn Settings")]
    [Tooltip("Jeda waktu (detik) saat Player freeze sebelum dikembalikan ke spawn point.")]
    [SerializeField] private float resetDelay = 0.6f;

    private bool isRespawning = false;

    public bool IsRespawning => isRespawning;

    private void Start()
    {
        if (playerMovement == null) playerMovement = FindAnyObjectByType<PlayerMovement>();
        if (moveCounter == null) moveCounter = FindAnyObjectByType<MoveCounter>();
        if (spawnManager == null) spawnManager = FindAnyObjectByType<PlayerSpawnManager>();

        SubscribeEvents();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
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
        // Cegah eksekusi berulang jika proses respawn sedang berjalan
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

        if (moveCounter != null)
            moveCounter.ResetCounter();

        if (playerMovement != null)
            playerMovement.SetInputEnabled(true);

        isRespawning = false;
    }
}