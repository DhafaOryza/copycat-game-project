using UnityEngine;

/// <summary>
/// Base class untuk semua objek interaktif di atas grid puzzle.
/// </summary>
public abstract class PuzzleObject : MonoBehaviour
{
    [Header("Base Grid Setup")]
    [SerializeField] protected PuzzleGridManager gridManager;
    [SerializeField] protected PuzzleOccupancyManager occupancyManager;

    protected Vector3Int currentCell;
    public Vector3Int CurrentCell => currentCell;

    protected virtual void Start()
    {
        InitializeGridPosition();
    }

    protected virtual void InitializeGridPosition()
    {
        if (gridManager == null) gridManager = PuzzleGridManager.Instance != null ? PuzzleGridManager.Instance : FindAnyObjectByType<PuzzleGridManager>();
        if (occupancyManager == null) occupancyManager = PuzzleOccupancyManager.Instance != null ? PuzzleOccupancyManager.Instance : FindAnyObjectByType<PuzzleOccupancyManager>();

        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError($"[PuzzleObject] Dependensi belum lengkap pada {gameObject.name}!");
            return;
        }

        // Snap posisi ke tengah cell terdekat
        currentCell = gridManager.WorldToCell(transform.position);
        transform.position = gridManager.GetCellCenterWorld(currentCell);

        // Daftarkan diri ke occupancy manager
        occupancyManager.Register(this, currentCell);
    }

    /// <summary>
    /// Dipanggil ketika Player mendorong atau berinteraksi ke arah objek ini.
    /// Mengembalikan true jika aksi berhasil (mengonsumsi langkah), false jika ditolak.
    /// </summary>
    public abstract bool TryInteract(Vector3Int direction);
}