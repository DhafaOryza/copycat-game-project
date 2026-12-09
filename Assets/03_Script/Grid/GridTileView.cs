using UnityEngine;

public class GridTileView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Color _defaultColor = Color.white;

    public GridCoordinate Coordinate { get; private set; }
    public Color DefaultColor => _defaultColor;

    private void Awake()
    {
        if (spriteRenderer != null)
            _defaultColor = spriteRenderer.color;
    }

    /// <summary>
    /// Initializes the tile's coordinate data and updates the GameObject name for debugging.
    /// </summary>
    public void Initialize(GridCoordinate coordinate)
    {
        Coordinate = coordinate;
        gameObject.name = $"Tile_{coordinate.X}_{coordinate.Y}";

        if (spriteRenderer != null)
            _defaultColor = spriteRenderer.color;
    }

    /// <summary>
    /// Optional helper to adjust tile visual color (useful for future hovering/selection).
    /// </summary>
    public void SetColor(Color color)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = color;
    }

    public void ResetColor() => SetColor(DefaultColor);
}