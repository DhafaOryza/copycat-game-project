using UnityEngine;
using UnityEngine.Tilemaps;

public class PuzzleGridManager : MonoBehaviour
{
    public static PuzzleGridManager Instance { get; private set; }

    [Header("Tilemap References")]
    [Tooltip("Tilemap utama yang mendefinisikan lantai/area puzzle.")]
    [SerializeField] private Tilemap groundTilemap;

    [Tooltip("Tilemap rintangan/tembok yang menghalangi pergerakan.")]
    [SerializeField] private Tilemap wallTilemap;

    [Tooltip("Tilemap visual untuk efek seleksi atau highlight kotak.")]
    [SerializeField] private Tilemap highlightTilemap;

    public Tilemap GroundTimemap => groundTilemap;
    public Tilemap WallTilemap => wallTilemap;
    public Tilemap HighlightTilemap => highlightTilemap;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    #region Coordinate Conversion
    public Vector3Int WorldToCell(Vector3 worldPosition)
    {
        if (groundTilemap == null)
        {
            Debug.LogError("[PuzzleGridManager] GroundTilemap belum dipasang di Inspector!");
            return Vector3Int.zero;
        }

        return groundTilemap.WorldToCell(worldPosition);
    }

    public Vector3 GetCellCenterWorld(Vector3Int cellCoordinate)
    {
        if (groundTilemap == null)
        {
            Debug.LogError("[PuzzleGridManager] GroundTilemap belum dipasang di Inspector!");
            return Vector3.zero;
        }

        return groundTilemap.GetCellCenterWorld(cellCoordinate);
    }

    #endregion

    #region Tile Queries
    /// <summary>
    /// Mengecek apakah cell memiliki tile lantai (GroundTile).
    /// </summary>
    public bool HasGroundTile(Vector3Int cellCoordinate)
    {
        if (groundTilemap == null) return false;
        return groundTilemap.HasTile(cellCoordinate);
    }

    /// <summary>
    /// Mengecek apakah cell memiliki tile tembok (WallTile).
    /// </summary>
    public bool HasWallTile(Vector3Int cellCoordinate)
    {
        if (wallTilemap == null) return false;
        return wallTilemap.HasTile(cellCoordinate);
    }

    /// <summary>
    /// Mengecek apakah suatu cell berada di dalam area permainan puzzle yang valid.
    /// Pada Helltaker, area valid adalah area yang memiliki tile lantai (ground).
    /// </summary>
    public bool IsInsideMap(Vector3Int cellCoordinate)
    {
        if (groundTilemap == null) return false;

        // Validasi ganda: berada dalam boundary tilemap dan memiliki tile lantai
        bool withinBounds = groundTilemap.cellBounds.Contains(cellCoordinate);
        return withinBounds && groundTilemap.HasTile(cellCoordinate);
    }

    #endregion
}