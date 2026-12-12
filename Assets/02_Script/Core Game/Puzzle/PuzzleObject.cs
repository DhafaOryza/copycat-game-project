using UnityEngine;

/// <summary>
/// Base class untuk semua objek interaktif di atas grid puzzle.
/// Menyimpan Initial State Snapshot untuk keperluan full puzzle reset.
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

    // Snapshot kondisi awal
    protected Vector3Int initialCell;
    protected Vector3 initialWorldPos;
    protected bool initialActive;

    public Vector3Int InitialCell => initialCell;

    protected virtual void Start()
    {
        InitializeGridPosition();
        CaptureInitialState();
    }

    protected virtual void InitializeGridPosition()
    {
        EnsureDependencies();

        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError($"[PuzzleObject] Dependensi belum lengkap pada objek '{gameObject.name}'!");
            return;
        }

        currentCell = gridManager.WorldToCell(transform.position);
        transform.position = gridManager.GetCellCenterWorld(currentCell);

        occupancyManager.Register(this, currentCell);
    }

    /// <summary>
    /// Menyimpan data kondisi awal objek saat level pertama kali dimuat.
    /// </summary>
    protected virtual void CaptureInitialState()
    {
        initialCell = currentCell;
        initialWorldPos = transform.position;
        initialActive = gameObject.activeSelf;
    }

    /// <summary>
    /// Mengembalikan objek ke kondisi awal yang telah dicatat pada snapshot.
    /// </summary>
    public virtual void ResetToInitialState()
    {
        gameObject.SetActive(initialActive);
        transform.position = initialWorldPos;
        currentCell = initialCell;
    }

    protected virtual void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
        }
    }

    public abstract InteractionResult TryInteract(Vector3Int direction);
}