using UnityEngine;

public class SkillRangeVisualizer : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Color validTargetColor = Color.green;

    private GridTileView highlightedTile;

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
    }

    public void ShowTargetHighlight(GridCoordinate targetCoord, bool isValid)
    {
        ClearHighlight();

        if (gridManager == null || !gridManager.IsInsideGrid(targetCoord)) return;

        // Hanya warnai hijau jika target valid
        if (isValid)
        {
            highlightedTile = gridManager.GetTileView(targetCoord);
            if (highlightedTile != null)
            {
                highlightedTile.SetColor(validTargetColor);
            }
        }
    }

    public void ClearHighlight()
    {
        if (highlightedTile != null)
        {
            highlightedTile.ResetColor();
            highlightedTile = null;
        }
    }
}