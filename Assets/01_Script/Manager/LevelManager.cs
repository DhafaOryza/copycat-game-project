using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles the logical grid map and executes grid-based movement.
/// </summary>
[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private float _gridSize = 1f;
    [SerializeField] private float _moveDuration = 0.15f;
    [SerializeField] private Vector2 _gridOrigin = new Vector2(0.5f, 0.5f);
    [SerializeField] private LayerMask _obstacleLayer;
    private readonly Dictionary<Vector2Int, EntityBase> _grid = new();

    public float MoveDuration => _moveDuration;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeGrid();
    }

    /// <summary>
    /// Converts a world position to a logical 2D grid coordinate.
    /// </summary>
    public Vector2Int WorldToGridPosition(Vector2 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition.x - _gridOrigin.x) / _gridSize + 0.5f);
        int y = Mathf.FloorToInt((worldPosition.y - _gridOrigin.y) / _gridSize + 0.5f);
        return new Vector2Int(x, y);
    }

    /// <summary>
    /// Converts a logical 2D grid coordinate back to a world position.
    /// </summary>
    public Vector2 GridToWorldPosition(Vector2Int gridPosition)
    {
        return new Vector2(
            _gridOrigin.x + gridPosition.x * _gridSize,
            _gridOrigin.y + gridPosition.y * _gridSize
        );
    }

    /// <summary>
    /// Registers all entities in the scene into the logical grid dictionary.
    /// </summary>
    private void InitializeGrid()
    {
        _grid.Clear();
        EntityBase[] entities = FindObjectsByType<EntityBase>(FindObjectsSortMode.None);

        foreach (EntityBase entity in entities)
        {
            PrepareEntityForGrid(entity);

            Vector2Int pos = WorldToGridPosition(entity.transform.position);
            entity.transform.position = GridToWorldPosition(pos); // Snap to cell center
            entity.SetGridPosition(pos);

            if (!_grid.ContainsKey(pos))
            {
                _grid[pos] = entity;
            }
            else
            {
                Debug.LogWarning($"Grid cell {pos} is already occupied. {entity.name} ignored.");
            }
        }
    }

    /// <summary>
    /// Ensures physics does not fight grid-based movement.
    /// </summary>
    private static void PrepareEntityForGrid(EntityBase entity)
    {
        var rb = entity.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            rb.interpolation = RigidbodyInterpolation2D.None;
        }

        var colliders = entity.GetComponents<Collider2D>();
        foreach (var col in colliders)
        {
            col.isTrigger = true;
        }
    }

    /// <summary>
    /// Attempts to move an entity in a specific direction. Fails if the target cell is occupied or blocked by an obstacle.
    /// </summary>
    public bool TryMove(EntityBase entity, Vector2Int direction)
    {
        if (direction == Vector2Int.zero) return false;

        Vector2Int targetPos = entity.GridPosition + direction;
        Vector2 targetWorldPos = GridToWorldPosition(targetPos);

        // 1. Cek apakah sel target sudah diisi oleh Entity lain (Player/Enemy/Generator)
        if (_grid.TryGetValue(targetPos, out var occupant) && occupant != entity)
            return false; 

        // 2. Cek apakah ada Tembok (Tilemap Collider) di posisi target
        // Pastikan Anda sudah mengatur Layer Tembok ke "Obstacle" dan memasukkan layer tersebut ke _obstacleLayer
        if (IsBlockedByObstacle(targetWorldPos))
        {
            return false; // Batal bergerak karena ada dinding/obstacle
        }

        StartCoroutine(ExecuteMove(entity, targetPos));
        return true;
    }

    /// <summary>
    /// Returns true when the target world position overlaps an obstacle-layer collider.
    /// </summary>
    private bool IsBlockedByObstacle(Vector2 targetWorldPos)
    {
        float radius = _gridSize * 0.4f;

        if (_obstacleLayer.value != 0)
        {
            Collider2D wallHit = Physics2D.OverlapCircle(targetWorldPos, radius, _obstacleLayer);
            if (wallHit != null)
                return true;
        }

        // Fallback: block any non-entity collider on the named "Obstacle" layer.
        int obstacleLayer = LayerMask.NameToLayer("Obstacle");
        if (obstacleLayer >= 0)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(targetWorldPos, radius);
            foreach (var hit in hits)
            {
                if (hit == null) continue;
                if (hit.GetComponent<EntityBase>() != null) continue;
                if (hit.gameObject.layer == obstacleLayer)
                    return true;
            }
        }

        return false;
    }

    private IEnumerator ExecuteMove(EntityBase entity, Vector2Int targetPos)
    {
        Vector2 targetWorld = GridToWorldPosition(targetPos);
        yield return entity.AnimateMove(targetWorld, _moveDuration);
        UpdateLogicalGrid(entity, targetPos);
    }

    private void UpdateLogicalGrid(EntityBase entity, Vector2Int newPosition)
    {
        if (_grid.TryGetValue(entity.GridPosition, out var current) && current == entity)
            _grid.Remove(entity.GridPosition);

        entity.SetGridPosition(newPosition);
        _grid[newPosition] = entity;
    }
}