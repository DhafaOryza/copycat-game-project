using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles the logical grid map and executes grid-based movement.
/// Satu sel = satu entity (untuk saat ini).
/// </summary>
[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private float _gridSize = 1f;
    [SerializeField] private float _moveDuration = 0.15f;
    [SerializeField] private Vector2 _gridOrigin = new Vector2(0.5f, 0.5f);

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
    /// Registers semua entity di scene ke grid dictionary.
    /// </summary>
    private void InitializeGrid()
    {
        _grid.Clear();
        EntityBase[] entities = FindObjectsByType<EntityBase>(FindObjectsSortMode.None);

        foreach (EntityBase entity in entities)
        {
            PrepareEntityForGrid(entity);

            Vector2Int pos = WorldToGridPosition(entity.transform.position);
            entity.transform.position = GridToWorldPosition(pos); // snap ke center cell
            entity.SetGridPosition(pos);

            if (_grid.ContainsKey(pos))
            {
                Debug.LogWarning($"Grid cell {pos} sudah diisi oleh {_grid[pos].name}, " +
                                 $"{entity.name} diabaikan (1 entity per cell).");
                continue;
            }

            _grid[pos] = entity;
        }
    }

    /// <summary>
    /// Ensures physics tidak melawan grid-based movement.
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
    /// Coba gerakkan entity ke arah `direction`. Gagal kalau sel target terisi.
    /// </summary>
    public bool TryMove(EntityBase entity, Vector2Int direction)
    {
        if (direction == Vector2Int.zero) return false;

        Vector2Int targetPos = entity.GridPosition + direction;

        if (_grid.TryGetValue(targetPos, out var occupant) && occupant != entity)
            return false; // sel target sudah ada entity lain

        StartCoroutine(ExecuteMove(entity, targetPos));
        return true;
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