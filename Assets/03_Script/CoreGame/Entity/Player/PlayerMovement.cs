using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private EntityVisualFacing visualFacing;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private Camera targetCamera;

    [Header("Starting Position")]
    [SerializeField] private GridCoordinate startingCoordinate = new GridCoordinate(0, 0);

    [Header("Hover Feedback Colors")]
    [SerializeField] private Color validMoveColor = Color.green;
    [SerializeField] private Color invalidMoveColor = Color.red;
    [SerializeField] private Color occupiedColor = Color.blue;

    public event Action<GridCoordinate, GridCoordinate> OnPlayerMoved;

    public GridCoordinate CurrentCoordinate { get; private set; }

    private GridTileView lastHoveredTile;
    private bool isPreviewActive = true;

    private void Awake()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (playerEntity == null) playerEntity = GetComponent<PlayerBaseEntity>();
        if (visualFacing == null) visualFacing = GetComponent<EntityVisualFacing>();
    }

    private void OnEnable()
    {
        if (playerEntity != null) playerEntity.OnEntityDied += HandlePlayerDied;
        if (turnManager != null) turnManager.OnTurnStateChanged += HandleTurnStateChanged;
    }

    private void OnDisable()
    {
        if (playerEntity != null) playerEntity.OnEntityDied -= HandlePlayerDied;
        if (turnManager != null) turnManager.OnTurnStateChanged -= HandleTurnStateChanged;
        ClearHover();
    }

    private void Start()
    {
        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError("PlayerMovement: Dependensi GridManager atau OccupancyManager hilang!", this);
            return;
        }

        CurrentCoordinate = startingCoordinate;

        if (!gridManager.IsInsideGrid(CurrentCoordinate))
        {
            CurrentCoordinate = new GridCoordinate(0, 0);
        }

        SnapToCoordinate(CurrentCoordinate);
        occupancyManager.Register(playerEntity, CurrentCoordinate);
    }

    private void Update()
    {
        if (gridManager == null || targetCamera == null || !isPreviewActive) return;
        if (turnManager != null && !turnManager.IsPlayerTurn) return;

        HandleTileHover();
    }

    private void HandleTurnStateChanged(TurnState newState)
    {
        if (newState != TurnState.PlayerTurn)
        {
            ClearHover();
        }
    }

    private void HandlePlayerDied(BaseEntity entity)
    {
        ClearHover();
        if (occupancyManager != null)
        {
            occupancyManager.Unregister(CurrentCoordinate);
        }
        enabled = false;
    }

    public void SetPreviewActive(bool active)
    {
        isPreviewActive = active;
        if (!active)
        {
            ClearHover();
        }
    }

    public void ClearHover()
    {
        if (lastHoveredTile != null)
        {
            lastHoveredTile.ResetColor();
            lastHoveredTile = null;
        }
    }

    private void HandleTileHover()
    {
        Vector3 mouseWorldPosition = GetMouseWorldPosition();
        GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(mouseWorldPosition);

        GridTileView currentTile = gridManager.IsInsideGrid(hoveredCoord)
            ? gridManager.GetTileView(hoveredCoord)
            : null;

        if (currentTile == lastHoveredTile) return;

        if (lastHoveredTile != null)
        {
            lastHoveredTile.ResetColor();
        }

        if (currentTile != null)
        {
            if (occupancyManager.IsTileOccupied(currentTile.Coordinate))
            {
                currentTile.SetColor(occupiedColor);
            }
            else if (IsValidDestination(currentTile.Coordinate))
            {
                currentTile.SetColor(validMoveColor);
            }
            else
            {
                currentTile.SetColor(invalidMoveColor);
            }
        }

        lastHoveredTile = currentTile;
    }

    public bool TryMoveTo(GridCoordinate destination)
    {
        if (turnManager != null && !turnManager.IsPlayerTurn) return false;
        if (!IsValidDestination(destination)) return false;

        GridCoordinate previous = CurrentCoordinate;
        Vector2 moveDirection = new Vector2(destination.X - CurrentCoordinate.X, destination.Y - CurrentCoordinate.Y);

        occupancyManager.MoveEntity(playerEntity, previous, destination);
        CurrentCoordinate = destination;
        SnapToCoordinate(CurrentCoordinate);

        if (visualFacing != null)
        {
            visualFacing.SetFacingFromMovement(moveDirection);
        }

        ClearHover();

        // Notifikasi visual/facing
        OnPlayerMoved?.Invoke(previous, CurrentCoordinate);

        // Commit general Player Action untuk TurnManager
        PlayerActionSystem.CommitAction(PlayerActionType.Move, true, CurrentCoordinate);
        return true;
    }

    /// <summary>
    /// Menjalankan Wait Action (diam 1 giliran).
    /// </summary>
    public bool ExecuteWait()
    {
        if (turnManager != null && !turnManager.IsPlayerTurn) return false;

        Debug.Log("<color=yellow>[PlayerMovement]</color> Player memilih WAIT (diam di tempat).");
        ClearHover();

        // Wait menghabiskan turn tanpa mengubah posisi atau mana
        PlayerActionSystem.CommitAction(PlayerActionType.Wait, true, CurrentCoordinate);
        return true;
    }

    public bool IsValidDestination(GridCoordinate destination)
    {
        if (!gridManager.IsInsideGrid(destination)) return false;
        if (occupancyManager.IsTileOccupied(destination)) return false;

        int dx = Mathf.Abs(destination.X - CurrentCoordinate.X);
        int dy = Mathf.Abs(destination.Y - CurrentCoordinate.Y);

        return Mathf.Max(dx, dy) == 1;
    }

    private void SnapToCoordinate(GridCoordinate coordinate)
    {
        Vector3 worldPos = gridManager.GetWorldPosition(coordinate);
        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
    }

    public Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = -targetCamera.transform.position.z;
        return targetCamera.ScreenToWorldPoint(mouseScreen);
    }

    public void TeleportTo(GridCoordinate destination)
    {
        Vector2 moveDir = new Vector2(destination.X - CurrentCoordinate.X, destination.Y - CurrentCoordinate.Y);

        CurrentCoordinate = destination;
        SnapToCoordinate(CurrentCoordinate);

        if (visualFacing != null)
            visualFacing.SetFacingFromMovement(moveDir);
    }

    public void ResetToStartingPosition()
    {
        if (occupancyManager != null)
            occupancyManager.MoveEntity(playerEntity, CurrentCoordinate, startingCoordinate);
        
        CurrentCoordinate = startingCoordinate;
        SnapToCoordinate(CurrentCoordinate);

        if (visualFacing != null)
            visualFacing.SetFacing(EntityVisualFacing.Direction.Right);
    }
}