using System.Collections.Generic;
using UnityEngine;

public class SkillRangeVisualizer : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Color rangeColor = new Color(0.2f, 0.5f, 1f, 0.7f); // BIRU untuk jangkauan / tujuan
    [SerializeField] private Color validAttackColor = Color.red;                 // MERAH untuk target serangan valid
    [SerializeField] private Color validDodgeColor = Color.green;                          // MERAH untuk target valid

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
    /// Menampilkan seluruh petak jangkauan sepanjang nilai Range dalam warna BIRU.
    /// </summary>
    public void ShowSkillRange(GridCoordinate playerCoord, SkillCardDataSO skillData)
    {
        ClearHighlight();

        if (gridManager == null || skillData == null) return;

        int range = 1;
        if (skillData.StatsData != null)
        {
            float rangeVal = skillData.StatsData.GetStatValue("Range", -1f);
            if (rangeVal > 0f)
            {
                range = Mathf.RoundToInt(rangeVal);
            }
            else
            {
                Debug.LogWarning($"[SkillRangeVisualizer] Stat 'Range' tidak ditemukan pada {skillData.SkillName}. Menggunakan default Range 1.");
            }
        }

        // Loop untuk 4 arah cardinal sepanjang nilai Range
        foreach (var dir in CardinalDirections)
        {
            for (int step = 1; step <= range; step++)
            {
                GridCoordinate target = new GridCoordinate(playerCoord.X + dir.dx * step, playerCoord.Y + dir.dy * step);

                // Jika keluar dari batas grid, hentikan pembuatan tile ke arah ini
                if (!gridManager.IsInsideGrid(target)) break;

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
    /// Memperbarui visual tile saat kursor diarahkan ke Enemy di dalam jangkauan Range.
    /// </summary>
    public void UpdateHoverTarget(GridCoordinate playerCoord, GridCoordinate hoveredCoord, SkillCardDataSO skillData, SkillTargetValidator validator)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null)
            {
                prevTile.SetColor(rangeColor);
            }
        }

        if (activeRangeCoords.Contains(hoveredCoord) && validator != null)
        {
            if (validator.ValidateSmallSwordTarget(playerCoord, hoveredCoord, skillData, out _))
            {
                GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
                if (currentTile != null)
                {
                    currentTile.SetColor(validAttackColor);
                }
            }
        }

        lastHoveredTarget = hoveredCoord;
    }

    public void ShowDodgeDestinations(List<GridCoordinate> destination)
    {
        ClearHighlight();

        if (gridManager == null || destination == null) return;

        for (int i = 0 ; i < destination.Count; i++)
        {
            GridCoordinate target = destination[i];
            activeRangeCoords.Add(target);

            GridTileView tile = gridManager.GetTileView(target);
            if (tile != null)
                tile.SetColor(rangeColor);
        }
    }

    public void UpdateHoverDodge(GridCoordinate hoveredCoord, List<GridCoordinate> validDestination)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null) prevTile.SetColor(rangeColor);
        }

        if (validDestination != null && validDestination.Contains(hoveredCoord))
        {
            GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
            if (currentTile != null)
                currentTile.SetColor(validDodgeColor);
        }

        lastHoveredTarget = hoveredCoord;
    }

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