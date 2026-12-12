using UnityEngine;

/// <summary>
/// Mengelola titik spawn Player di dalam level dan menyinkronkannya dengan grid.
/// Mengambil dependensi dari Inspector atau GameManager.Instance.
/// </summary>
public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("Referensi ke PuzzleGridManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private PuzzleGridManager gridManager;

    [Tooltip("Referensi ke PlayerMovement. Jika kosong, akan mencari di scene.")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Spawn Points")]
    [Tooltip("Titik awal Player saat memulai dan saat mengulang (respawn). Wajib diisi.")]
    [SerializeField] private Transform initialSpawnPoint;

    [Tooltip("Titik spawn untuk level berikutnya (opsional / persiapan batch mendatang).")]
    [SerializeField] private Transform nextLevelSpawnPoint;

    public Transform InitialSpawnPoint => initialSpawnPoint;
    public Transform NextLevelSpawnPoint => nextLevelSpawnPoint;

    private void Start()
    {
        EnsureDependencies();
        InitializePlayerSpawn();
    }

    private void EnsureDependencies()
    {
        if (gridManager == null && GameManager.Instance != null)
        {
            gridManager = GameManager.Instance.GridManager;
        }

        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
    }

    /// <summary>
    /// Menempatkan Player tepat di Initial Spawn Point saat scene dimulai.
    /// </summary>
    private void InitializePlayerSpawn()
    {
        if (initialSpawnPoint == null)
        {
            Debug.LogError("[PlayerSpawnManager] Initial Spawn Point belum diatur di Inspector!");
            return;
        }

        if (playerMovement != null)
        {
            playerMovement.TeleportTo(initialSpawnPoint.position);
        }
    }

    /// <summary>
    /// Mengambil posisi tengah Cell dari Initial Spawn Point dalam koordinat World.
    /// </summary>
    public Vector3 GetInitialSpawnWorldPosition()
    {
        if (initialSpawnPoint == null)
        {
            Debug.LogError("[PlayerSpawnManager] Initial Spawn Point bernilai null!");
            return Vector3.zero;
        }

        EnsureDependencies();

        if (gridManager != null)
        {
            Vector3Int cell = gridManager.WorldToCell(initialSpawnPoint.position);
            return gridManager.GetCellCenterWorld(cell);
        }

        return initialSpawnPoint.position;
    }

    private void OnDrawGizmos()
    {
        // Visualisasi titik spawn di Scene View
        if (initialSpawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(initialSpawnPoint.position, Vector3.one * 0.8f);
        }

        if (nextLevelSpawnPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(nextLevelSpawnPoint.position, Vector3.one * 0.8f);
        }
    }
}