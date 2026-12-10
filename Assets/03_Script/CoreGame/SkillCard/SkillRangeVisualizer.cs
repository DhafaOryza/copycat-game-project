using System.Collections.Generic;
using UnityEngine;

public class SkillRangeVisualizer : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Color rangeColor = new Color(0.2f, 0.5f, 1f, 0.7f); // BIRU untuk jangkauan
    [SerializeField] private Color validTargetColor = Color.red;                 // MERAH untuk target valid

    private readonly List<GridCoordinate> activeRangeCoords = new List<GridCoordinate>();
    private GridCoordinate lastHoveredTarget = new GridCoordinate(-999, -999);

    private static readonly (int dx, int dy)[] CardinalDirections =
    {
        (0, 1), (0, -1), (1, 0), (-1, 0)
    };

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
    }

    /// <summary>
    /// Menampilkan seluruh petak jangkauan skill dalam warna BIRU.
    /// </summary>
    public void ShowSkillRange(GridCoordinate playerCoord, SkillCardDataSO skillData)
    {
        ClearHighlight();

        if (gridManager == null || skillData == null) return;

        // Untuk Small Sword: 4 arah cardinal jarak 1
        foreach (var dir in CardinalDirections)
        {
            GridCoordinate target = new GridCoordinate(playerCoord.X + dir.dx, playerCoord.Y + dir.dy);
            if (gridManager.IsInsideGrid(target))
            {
                activeRangeCoords.Add(target);
                GridTileView tile = gridManager.GetTileView(target);
                if (tile != null)
                {
                    tile.SetColor(rangeColor);
                }
            }
        }
    }

    /// <summary>
    /// Memperbarui visual saat kursor melayang di atas tile:
    /// - Jika kursor di atas Enemy yang valid di area jangkauan: warnai MERAH.
    /// - Jika kursor keluar: kembalikan ke warna BIRU.
    /// </summary>
    public void UpdateHoverTarget(GridCoordinate playerCoord, GridCoordinate hoveredCoord, SkillTargetValidator validator)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        // 1. Kembalikan tile hover sebelumnya ke warna BIRU jika masih dalam jangkauan
        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null)
            {
                prevTile.SetColor(rangeColor);
            }
        }

        // 2. Jika tile baru berada di dalam jangkauan dan memiliki Enemy yang valid: warnai MERAH
        if (activeRangeCoords.Contains(hoveredCoord) && validator != null)
        {
            if (validator.ValidateSmallSwordTarget(playerCoord, hoveredCoord, out _))
            {
                GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
                if (currentTile != null)
                {
                    currentTile.SetColor(validTargetColor);
                }
            }
        }

        lastHoveredTarget = hoveredCoord;
    }

    /// <summary>
    /// Membersihkan seluruh warna highlight jangkauan dan target.
    /// </summary>
    public void ClearHighlight()
    {
        if (gridManager == null) return;

        for (int i = 0; i < activeRangeCoords.Count; i++)
        {
            GridTileView tile = gridManager.GetTileView(activeRangeCoords[i]);
            if (tile != null)
            {
                tile.ResetColor();
            }
        }

        activeRangeCoords.Clear();
        lastHoveredTarget = new GridCoordinate(-999, -999);
    }
}