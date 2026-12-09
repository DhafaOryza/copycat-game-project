using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Camera targetCamera;

    [Header("Starting Position")]
    [SerializeField] private GridCoordinate startingCoordinate = new GridCoordinate(0, 0);

    [Header("Hover Feedback Colors")]
    [SerializeField] private Color validMoveColor = Color.green;
    [SerializeField] private Color invalidMoveColor = Color.red;
    [SerializeField] private Color occupiedColor = Color.blue;

    // Movement notification event: sends (previousCoordinate, newCoordinate)
    public event Action<GridCoordinate, GridCoordinate> OnPlayerMoved;

    public GridCoordinate CurrentCoordinate { get; private set; }

    private GridTileView lastHoveredTile;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Start()
    {
        if (gridManager == null)
        {
            Debug.LogError("PlayerMovement: GridManager reference is missing!", this);
            return;
        }

        // Initialize Player coordinate and snap to world position
        CurrentCoordinate = startingCoordinate;

        if (!gridManager.IsInsideGrid(CurrentCoordinate))
        {
            Debug.LogWarning($"PlayerMovement: Starting coordinate {startingCoordinate} is outside grid boundaries. Defaulting to (0, 0).", this);
            CurrentCoordinate = new GridCoordinate(0, 0);
        }

        SnapToCoordinate(CurrentCoordinate);

        // Mark player's initial tile visual as occupied
        GridTileView initialTile = gridManager.GetTileView(CurrentCoordinate);
        if (initialTile != null)
        {
            initialTile.SetColor(occupiedColor);
        }
    }

    private void Update()
    {
        if (gridManager == null || targetCamera == null) return;

        HandleTileHover();
        HandleMouseClick();
    }

    /// <summary>
    /// Converts mouse position to world space, tracks hovered tile, and applies feedback colors.
    /// </summary>
    private void HandleTileHover()
    {
        Vector3 mouseWorldPosition = GetMouseWorldPosition();
        GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(mouseWorldPosition);

        GridTileView currentTile = gridManager.IsInsideGrid(hoveredCoord)
            ? gridManager.GetTileView(hoveredCoord)
            : null;

        // Tile did not change this frame
        if (currentTile == lastHoveredTile) return;

        // 1. Restore previous tile visual
        if (lastHoveredTile != null)
        {
            if (IsTileOccupied(lastHoveredTile.Coordinate))
            {
                lastHoveredTile.SetColor(occupiedColor);
            }
            else
            {
                lastHoveredTile.ResetColor();
            }
        }

        // 2. Color new hovered tile
        if (currentTile != null)
        {
            if (IsTileOccupied(currentTile.Coordinate))
            {
                // Entity-occupied tiles always remain blue
                currentTile.SetColor(occupiedColor);
            }
            else if (IsValidDestination(currentTile.Coordinate))
            {
                // Neighboring valid empty tile
                currentTile.SetColor(validMoveColor);
            }
            else
            {
                // Invalid destination (too far or self)
                currentTile.SetColor(invalidMoveColor);
            }
        }

        lastHoveredTile = currentTile;
    }

    /// <summary>
    /// Listens for left-click and initiates movement if destination is valid.
    /// </summary>
    private void HandleMouseClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 mouseWorldPosition = GetMouseWorldPosition();
        GridCoordinate clickedCoord = gridManager.GetGridCoordinate(mouseWorldPosition);

        if (IsValidDestination(clickedCoord))
        {
            ExecuteMove(clickedCoord);
        }
    }

    /// <summary>
    /// Executes the move, updates visual states, and notifies listeners.
    /// </summary>
    private void ExecuteMove(GridCoordinate destination)
    {
        GridCoordinate previousCoordinate = CurrentCoordinate;

        // Reset previous tile color since player left it
        GridTileView previousTile = gridManager.GetTileView(previousCoordinate);
        if (previousTile != null)
        {
            previousTile.ResetColor();
        }

        // Update coordinate and world position
        CurrentCoordinate = destination;
        SnapToCoordinate(CurrentCoordinate);

        // Highlight new occupied tile
        GridTileView newTile = gridManager.GetTileView(CurrentCoordinate);
        if (newTile != null)
        {
            newTile.SetColor(occupiedColor);
        }

        // Keep hover state synchronized
        lastHoveredTile = newTile;

        // Notify systems (e.g., TurnManager in future milestones)
        OnPlayerMoved?.Invoke(previousCoordinate, CurrentCoordinate);
    }

    /// <summary>
    /// Checks 8-directional King's movement distance: max distance 1 in Chebyshev metric.
    /// </summary>
    public bool IsValidDestination(GridCoordinate destination)
    {
        if (!gridManager.IsInsideGrid(destination)) return false;
        if (IsTileOccupied(destination)) return false;

        int deltaX = Mathf.Abs(destination.X - CurrentCoordinate.X);
        int deltaY = Mathf.Abs(destination.Y - CurrentCoordinate.Y);

        // Chebyshev distance: Max(dx, dy)
        // distance == 1 means an 8-way adjacent neighboring tile
        return Mathf.Max(deltaX, deltaY) == 1;
    }

    /// <summary>
    /// Checks whether a tile is currently occupied.
    /// For this milestone, the Player's own tile is recognized as occupied.
    /// Can be expanded later for enemies without rewriting movement code.
    /// </summary>
    public bool IsTileOccupied(GridCoordinate coordinate)
    {
        return coordinate == CurrentCoordinate;
    }

    private void SnapToCoordinate(GridCoordinate coordinate)
    {
        Vector3 worldPos = gridManager.GetWorldPosition(coordinate);
        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        // In 2D orthographic, distance between camera and plane (z = 0)
        mouseScreenPosition.z = -targetCamera.transform.position.z;
        return targetCamera.ScreenToWorldPoint(mouseScreenPosition);
    }
}