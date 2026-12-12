using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Bertanggung jawab atas sistem koordinat grid puzzle dan query status tile.
/// Komponen biasa tanpa Singleton (diakses melalui GameManager.Instance.GridManager).
/// </summary>
public class PuzzleGridManager : MonoBehaviour
{
    [Header("Tilemap References")]
    [Tooltip("Tilemap utama yang mendefinisikan lantai/area puzzle.")]
    [SerializeField] private Tilemap groundTilemap;

    [Tooltip("Tilemap rintangan/tembok yang menghalangi pergerakan.")]
    [SerializeField] private Tilemap wallTilemap;

    [Tooltip("Tilemap visual untuk efek seleksi atau highlight kotak.")]
    [SerializeField] private Tilemap highlightTilemap;

    public Tilemap GroundTilemap => groundTilemap;
    public Tilemap WallTilemap => wallTilemap;
    public Tilemap HighlightTilemap => highlightTilemap;

    #region Coordinate Conversions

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

    public bool HasGroundTile(Vector3Int cellCoordinate)
    {
        if (groundTilemap == null) return false;
        return groundTilemap.HasTile(cellCoordinate);
    }

    public bool HasWallTile(Vector3Int cellCoordinate)
    {
        if (wallTilemap == null) return false;
        return wallTilemap.HasTile(cellCoordinate);
    }

    public bool IsInsideMap(Vector3Int cellCoordinate)
    {
        if (groundTilemap == null) return false;

        bool withinBounds = groundTilemap.cellBounds.Contains(cellCoordinate);
        return withinBounds && groundTilemap.HasTile(cellCoordinate);
    }

    #endregion
}