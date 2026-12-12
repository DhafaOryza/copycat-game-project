using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur proses freeze, delay, teleportasi, dan reset counter saat batas langkah habis.
/// Mendengarkan event dari MoveCounter dan mengambil dependensi dari GameManager.Instance.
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

    [Header("Respawn Settings")]
    [Tooltip("Jeda waktu (detik) saat Player freeze sebelum dikembalikan ke spawn point.")]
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
        }

        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
    }

    private void SubscribeEvents()
    {
        if (moveCounter != null)
        {
            // Hindari double subscription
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

    /// <summary>
    /// Dipanggil saat MoveCounter memicu event batas langkah tercapai (Remaining == 0).
    /// </summary>
    private void HandleMoveLimitReached()
    {
        if (isRespawning) return;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        // 1. Bekukan input kontrol Player (Freeze)
        if (playerMovement != null)
        {
            playerMovement.SetInputEnabled(false);
        }

        // 2. Jeda delay tanpa menghentikan waktu permainan (tanpa Time.timeScale = 0)
        yield return new WaitForSeconds(resetDelay);

        // 3. Pindahkan posisi Player kembali ke Initial Spawn Point
        if (spawnManager != null && playerMovement != null)
        {
            Vector3 spawnWorldPos = spawnManager.GetInitialSpawnWorldPosition();
            playerMovement.TeleportTo(spawnWorldPos);
        }

        // 4. Reset sisa langkah kembali ke nilai Move Limit awal
        if (moveCounter != null)
        {
            moveCounter.ResetCounter();
        }

        // 5. Kembalikan kontrol kepada pemain
        if (playerMovement != null)
        {
            playerMovement.SetInputEnabled(true);
        }

        isRespawning = false;
    }
}