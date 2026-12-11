using System.Collections.Generic;
using UnityEngine;

public class SkillRangeVisualizer : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;

    [Header("Highlight Colors")]
    [SerializeField] private Color rangeColor = new Color(0.2f, 0.5f, 1f, 0.7f); // BIRU untuk jangkauan
    [SerializeField] private Color validAttackColor = Color.red;                 // MERAH untuk target serangan valid
    [SerializeField] private Color validDodgeColor = Color.green;                // HIJAU untuk tujuan Dodge valid

    private readonly List<GridCoordinate> activeRangeCoords = new List<GridCoordinate>();
    private GridCoordinate lastHoveredTarget = new GridCoordinate(-999, -999);

    private static readonly (int dx, int dy)[] CardinalDirections =
    {
        (0, 1), (0, -1), (1, 0), (-1, 0)
    };

    private static readonly (int dx, int dy)[] EightDirections =
    {
        (0, 1), (0, -1), (1, 0), (-1, 0),
        (1, 1), (1, -1), (-1, 1), (-1, -1)
    };

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
    }

    // ==========================================
    // 1. SMALL SWORD
    // ==========================================
    public void ShowSkillRange(GridCoordinate playerCoord, SkillCardDataSO skillData)
    {
        ClearHighlight();
        if (gridManager == null || skillData == null) return;

        int range = 1;
        if (skillData.StatsData != null)
        {
            float rangeVal = skillData.StatsData.GetStatValue("Range", -1f);
            if (rangeVal > 0f) range = Mathf.RoundToInt(rangeVal);
        }

        foreach (var dir in CardinalDirections)
        {
            for (int step = 1; step <= range; step++)
            {
                GridCoordinate target = new GridCoordinate(playerCoord.X + dir.dx * step, playerCoord.Y + dir.dy * step);
                if (!gridManager.IsInsideGrid(target)) break;

                activeRangeCoords.Add(target);
                GridTileView tile = gridManager.GetTileView(target);
                if (tile != null) tile.SetColor(rangeColor);
            }
        }
    }

    public void UpdateHoverTarget(GridCoordinate playerCoord, GridCoordinate hoveredCoord, SkillCardDataSO skillData, SkillTargetValidator validator)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null) prevTile.SetColor(rangeColor);
        }

        if (activeRangeCoords.Contains(hoveredCoord) && validator != null)
        {
            if (validator.ValidateSmallSwordTarget(playerCoord, hoveredCoord, skillData, out _))
            {
                GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
                if (currentTile != null) currentTile.SetColor(validAttackColor);
            }
        }

        lastHoveredTarget = hoveredCoord;
    }

    // ==========================================
    // 2. LONG RANGE (8 ARAH & STOP DI ENEMY PERTAMA)
    // ==========================================
    public void ShowLongRange(GridCoordinate playerCoord, SkillCardDataSO skillData)
    {
        ClearHighlight();
        if (gridManager == null || occupancyManager == null || skillData == null) return;

        int range = 1;
        if (skillData.StatsData != null)
        {
            float rangeVal = skillData.StatsData.GetStatValue("Range", -1f);
            if (rangeVal > 0f) range = Mathf.RoundToInt(rangeVal);
        }

        foreach (var dir in EightDirections)
        {
            for (int step = 1; step <= range; step++)
            {
                GridCoordinate target = new GridCoordinate(playerCoord.X + dir.dx * step, playerCoord.Y + dir.dy * step);

                if (!gridManager.IsInsideGrid(target)) break;

                activeRangeCoords.Add(target);
                GridTileView tile = gridManager.GetTileView(target);
                if (tile != null) tile.SetColor(rangeColor);

                // Jika petak ini ditempati oleh Enemy atau obstacle, hentikan penambahan tile ke arah ini!
                if (occupancyManager.IsTileOccupied(target))
                {
                    break;
                }
            }
        }
    }

    public void UpdateHoverLongRange(GridCoordinate playerCoord, GridCoordinate hoveredCoord, SkillCardDataSO skillData, SkillTargetValidator validator)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null) prevTile.SetColor(rangeColor);
        }

        if (activeRangeCoords.Contains(hoveredCoord) && validator != null)
        {
            if (validator.ValidateRangedAttackTarget(playerCoord, hoveredCoord, skillData, out _))
            {
                GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
                if (currentTile != null) currentTile.SetColor(validAttackColor);
            }
        }

        lastHoveredTarget = hoveredCoord;
    }

    // ==========================================
    // 3. DODGE
    // ==========================================
    public void ShowDodgeDestinations(List<GridCoordinate> destinations)
    {
        ClearHighlight();
        if (gridManager == null || destinations == null) return;

        for (int i = 0; i < destinations.Count; i++)
        {
            GridCoordinate target = destinations[i];
            activeRangeCoords.Add(target);
            GridTileView tile = gridManager.GetTileView(target);
            if (tile != null) tile.SetColor(rangeColor);
        }
    }

    public void UpdateHoverDodge(GridCoordinate hoveredCoord, List<GridCoordinate> validDestinations)
    {
        if (hoveredCoord == lastHoveredTarget) return;

        if (activeRangeCoords.Contains(lastHoveredTarget))
        {
            GridTileView prevTile = gridManager.GetTileView(lastHoveredTarget);
            if (prevTile != null) prevTile.SetColor(rangeColor);
        }

        if (validDestinations != null && validDestinations.Contains(hoveredCoord))
        {
            GridTileView currentTile = gridManager.GetTileView(hoveredCoord);
            if (currentTile != null) currentTile.SetColor(validDodgeColor);
        }

        lastHoveredTarget = hoveredCoord;
    }

    // ==========================================
    // 4. CLEANUP
    // ==========================================
    public void ClearHighlight()
    {
        if (gridManager == null) return;

        for (int i = 0; i < activeRangeCoords.Count; i++)
        {
            GridTileView tile = gridManager.GetTileView(activeRangeCoords[i]);
            if (tile != null) tile.ResetColor();
        }

        activeRangeCoords.Clear();
        lastHoveredTarget = new GridCoordinate(-999, -999);
    }
}