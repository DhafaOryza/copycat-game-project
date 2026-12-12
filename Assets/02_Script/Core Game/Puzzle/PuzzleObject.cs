using UnityEngine;

/// <summary>
/// Base class untuk semua objek interaktif di atas grid puzzle.
/// Mengambil dependensi dari Inspector atau GameManager.Instance.
/// </summary>
public abstract class PuzzleObject : MonoBehaviour
{
    [Header("Base Grid Setup")]
    [Tooltip("Referensi ke PuzzleGridManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] protected PuzzleGridManager gridManager;

    [Tooltip("Referensi ke PuzzleOccupancyManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] protected PuzzleOccupancyManager occupancyManager;

    protected Vector3Int currentCell;
    public Vector3Int CurrentCell => currentCell;

    protected virtual void Start()
    {
        InitializeGridPosition();
    }

    /// <summary>
    /// Menyelaraskan posisi awal objek ke tengah cell Tilemap dan mendaftarkannya ke OccupancyManager.
    /// </summary>
    protected virtual void InitializeGridPosition()
    {
        EnsureDependencies();

        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError($"[PuzzleObject] Dependensi belum lengkap pada objek '{gameObject.name}'!");
            return;
        }

        // Snap posisi GameObject ke tengah cell terdekat
        currentCell = gridManager.WorldToCell(transform.position);
        transform.position = gridManager.GetCellCenterWorld(currentCell);

        // Daftarkan koordinat objek ke occupancy manager
        occupancyManager.Register(this, currentCell);
    }

    protected virtual void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
        }
    }

    /// <summary>
    /// Dipanggil ketika Player mendorong atau berinteraksi ke arah objek ini.
    /// Mengembalikan true jika aksi berhasil (mengonsumsi langkah), false jika ditolak.
    /// </summary>
    public abstract InteractionResult TryInteract(Vector3Int direction);
}