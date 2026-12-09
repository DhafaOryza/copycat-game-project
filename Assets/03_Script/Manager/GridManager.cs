using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Dimensions")]
    [Min(1)]
    [SerializeField] private int width = 8;
    [Min(1)]
    [SerializeField] private int height = 8;
    [Min(0.1f)]
    [SerializeField] private float cellSize = 1f;

    [Header("World Positioning")]
    [Tooltip("World position of the bottom-left corner of tile (0, 0)")]
    [SerializeField] private Vector2 origin = Vector2.zero;

    [Header("Visual Prefab")]
    [SerializeField] private GridTileView tilePrefab;
    [SerializeField] private Transform tileContainer;

    private GridTileView[,] gridTiles;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;
    public Vector2 Origin => origin;

    private void Start()
    {
        GenerateGrid();
    }

    /// <summary>
    /// Instantiates grid tiles across width and height. Cleans up existing tiles to prevent duplication.
    /// </summary>
    public void GenerateGrid()
    {
        if (tilePrefab == null)
        {
            Debug.LogError("GridManager: Tile Prefab is not assigned! Aborting grid generation.", this);
            return;
        }

        ClearGrid();

        gridTiles = new GridTileView[width, height];

        Transform parentTransform = tileContainer != null ? tileContainer : transform;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridCoordinate coord = new GridCoordinate(x, y);
                Vector3 worldPos = GetWorldPosition(coord);

                GridTileView tileInstance = Instantiate(tilePrefab, worldPos, Quaternion.identity, parentTransform);
                tileInstance.Initialize(coord);

                gridTiles[x, y] = tileInstance;
            }
        }
    }

    /// <summary>
    /// Destroys all current tile visual instances and resets the internal grid array.
    /// </summary>
    public void ClearGrid()
    {
        if (gridTiles == null) return;

        for (int x = 0; x < gridTiles.GetLength(0); x++)
        {
            for (int y = 0; y < gridTiles.GetLength(1); y++)
            {
                if (gridTiles[x, y] != null)
                {
                    Destroy(gridTiles[x, y].gameObject);
                }
            }
        }

        gridTiles = null;
    }

    /// <summary>
    /// Checks whether a given coordinate lies within the grid bounds.
    /// </summary>
    public bool IsInsideGrid(GridCoordinate coordinate)
    {
        return coordinate.X >= 0 && coordinate.X < width &&
               coordinate.Y >= 0 && coordinate.Y < height;
    }

    /// <summary>
    /// Converts a GridCoordinate to the center world position of that tile.
    /// </summary>
    public Vector3 GetWorldPosition(GridCoordinate coordinate)
    {
        float worldX = origin.x + (coordinate.X * cellSize) + (cellSize * 0.5f);
        float worldY = origin.y + (coordinate.Y * cellSize) + (cellSize * 0.5f);
        return new Vector3(worldX, worldY, 0f);
    }

    /// <summary>
    /// Converts an arbitrary world position to the corresponding GridCoordinate.
    /// Does not clamp; use IsInsideGrid() to check validity.
    /// </summary>
    public GridCoordinate GetGridCoordinate(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition.x - origin.x) / cellSize);
        int y = Mathf.FloorToInt((worldPosition.y - origin.y) / cellSize);
        return new GridCoordinate(x, y);
    }

    /// <summary>
    /// Retrieves the tile view at the given coordinate, or null if outside grid.
    /// </summary>
    public GridTileView GetTileView(GridCoordinate coordinate)
    {
        if (!IsInsideGrid(coordinate) || gridTiles == null)
        {
            return null;
        }

        return gridTiles[coordinate.X, coordinate.Y];
    }

    private void OnDrawGizmosSelected()
    {
        // Visual aid in editor to preview grid boundaries
        Gizmos.color = Color.cyan;
        Vector3 size = new Vector3(width * cellSize, height * cellSize, 0f);
        Vector3 center = new Vector3(origin.x + size.x * 0.5f, origin.y + size.y * 0.5f, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}