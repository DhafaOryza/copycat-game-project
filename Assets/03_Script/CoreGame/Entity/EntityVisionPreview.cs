using System.Collections.Generic;
using UnityEngine;

public class EntityVisionPreview : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Color visionColor = new Color(1f, 0f, 0f, 0.5f);

    private readonly List<GridTileView> highlightedTiles = new();

    public void ShowVision(GridCoordinate centerCoordinate, int visionRange)
    {
        ClearPreview();

        for (int x = -visionRange; x <= visionRange; x++)
        {
            for (int y = -visionRange; y <= visionRange; y++)
            {
                if (x == 0 && y == 0) continue;

                GridCoordinate target = new GridCoordinate(centerCoordinate.X + x, centerCoordinate.Y + y);

                if (gridManager.IsInsideGrid(target))
                {
                    GridTileView tile = gridManager.GetTileView(target);
                    if (tile != null)
                    {
                        tile.SetColor(visionColor);
                        highlightedTiles.Add(tile);
                    }
                }
            }
        }
    }

    public void ClearPreview()
    {
        foreach (var tile in highlightedTiles)
        {
            if (tile != null)
            {
                tile.ResetColor();
            }
        }
        highlightedTiles.Clear();
    }
}