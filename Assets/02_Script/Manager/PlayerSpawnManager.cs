using UnityEngine;

/// <summary>
/// Mengelola posisi spawn Player di dalam level dan menyinkronkannya dengan grid.
/// </summary>
public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PuzzleGridManager gridManager;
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
        if (gridManager == null)
        {
            gridManager = PuzzleGridManager.Instance != null 
                ? PuzzleGridManager.Instance 
                : FindAnyObjectByType<PuzzleGridManager>();
        }

        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }

        InitializePlayerSpawn();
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
            Debug.LogError("[PlayerSpawnManager] Initial Spawn Point null!");
            return Vector3.zero;
        }

        if (gridManager != null)
        {
            Vector3Int cell = gridManager.WorldToCell(initialSpawnPoint.position);
            return gridManager.GetCellCenterWorld(cell);
        }

        return initialSpawnPoint.position;
    }

    private void OnDrawGizmos()
    {
        // Visualisasi spawn point di Scene View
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