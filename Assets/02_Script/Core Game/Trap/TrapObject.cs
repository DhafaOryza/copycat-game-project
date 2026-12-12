using UnityEngine;

/// <summary>
/// Objek perangkap lantai individu. Menampilkan visual jarum masuk (OFF) atau jarum naik (ON).
/// </summary>
public class TrapObject : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PuzzleGridManager gridManager;

    [Header("Visual States")]
    [Tooltip("Visual ketika jarum trap masuk ke lantai (Aman).")]
    [SerializeField] private GameObject visualOff;

    [Tooltip("Visual ketika jarum trap naik ke permukaan (Bahaya).")]
    [SerializeField] private GameObject visualOn;

    private Vector3Int cellCoordinate;
    public Vector3Int CellCoordinate => cellCoordinate;

    private void Start()
    {
        InitializeGridPosition();
    }

    public void InitializeGridPosition()
    {
        if (gridManager == null && GameManager.Instance != null)
        {
            gridManager = GameManager.Instance.GridManager;
        }

        if (gridManager != null)
        {
            cellCoordinate = gridManager.WorldToCell(transform.position);
            transform.position = gridManager.GetCellCenterWorld(cellCoordinate);
        }
    }

    /// <summary>
    /// Mengubah status visual trap (ON = jarum naik, OFF = jarum turun).
    /// </summary>
    public void SetState(bool isOn)
    {
        if (visualOff != null) visualOff.SetActive(!isOn);
        if (visualOn != null) visualOn.SetActive(isOn);
    }
}