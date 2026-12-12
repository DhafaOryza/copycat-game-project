using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central manager for the level. Parses rules, handles win/lose conditions,
/// and acts as the logical map for movement.
/// </summary>
[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private float _gridSize = 1f;
    [SerializeField] private float _moveDuration = 0.15f;
    [SerializeField] private Vector2 _gridOrigin = new Vector2(0.5f, 0.5f);

    private readonly Dictionary<Vector2Int, List<EntityBase>> _grid = new();
    private readonly HashSet<(EntityType, PropertyType)> _activeRules = new();

    private bool _isBabaActive = false; // false di awal supaya tidak log "Game Over" di frame pertama

    public float MoveDuration => _moveDuration;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        InitializeGrid();
        UpdateRules();
        // Set status awal sesuai rule yang sudah ada di scene
        _isBabaActive = _activeRules.Contains((EntityType.BABA, PropertyType.YOU));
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
            entity.transform.position = GridToWorldPosition(pos); // snap to cell center
            entity.SetGridPosition(pos);

            if (!_grid.ContainsKey(pos)) _grid[pos] = new List<EntityBase>();
            _grid[pos].Add(entity);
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
            rb.interpolation = RigidbodyInterpolation2D.None; // penting: jangan interpolate
        }

        // Keep colliders for raycasts/triggers but don't let them physically block transform movement.
        var colliders = entity.GetComponents<Collider2D>();
        foreach (var col in colliders)
        {
            col.isTrigger = true;
        }
    }

    /// <summary>
    /// Handles the movement request. Checks for pushes and executes them synchronously.
    /// </summary>
    public bool TryMove(EntityBase entity, Vector2Int direction)
    {
        if (direction == Vector2Int.zero) return false;

        var entitiesToMove = new List<EntityBase>();
        var targetPositions = new List<Vector2Int>();

        if (!CheckPath(entity, direction, entitiesToMove, targetPositions)) return false;

        StartCoroutine(ExecuteMove(entitiesToMove, targetPositions));
        return true;
    }

    /// <summary>
    /// Recursively checks the target cell. If an entity is PUSHable, it adds it to the move list.
    /// </summary>
    private bool CheckPath(
        EntityBase currentEntity,
        Vector2Int direction,
        List<EntityBase> entitiesToMove,
        List<Vector2Int> targetPositions)
    {
        Vector2Int targetPos = currentEntity.GridPosition + direction;

        if (_grid.TryGetValue(targetPos, out var entitiesAtTarget))
        {
            foreach (var targetEntity in entitiesAtTarget)
            {
                if (targetEntity == currentEntity) continue;

                // Blocked by STOP
                if (_activeRules.Contains((targetEntity.EntityType, PropertyType.STOP)))
                    return false;

                bool isPushable = _activeRules.Contains((targetEntity.EntityType, PropertyType.PUSH))
                                  || IsTextEntity(targetEntity.EntityType);

                if (isPushable)
                {
                    if (entitiesToMove.Contains(targetEntity)) continue;

                    entitiesToMove.Add(targetEntity);
                    targetPositions.Add(targetEntity.GridPosition + direction);

                    if (!CheckPath(targetEntity, direction, entitiesToMove, targetPositions))
                        return false;
                }
                // Non-pushable, non-stop → passable.
            }
        }

        if (!entitiesToMove.Contains(currentEntity))
        {
            entitiesToMove.Add(currentEntity);
            targetPositions.Add(targetPos);
        }

        return true;
    }

    private static bool IsTextEntity(EntityType type)
    {
        return type.ToString().StartsWith("TEXT_");
    }

    /// <summary>
    /// Animates all gathered entities simultaneously.
    /// </summary>
    private IEnumerator ExecuteMove(List<EntityBase> entities, List<Vector2Int> targetPositions)
    {
        int count = Mathf.Min(entities.Count, targetPositions.Count);

        for (int i = 0; i < count; i++)
        {
            Vector2 targetWorld = GridToWorldPosition(targetPositions[i]);
            StartCoroutine(entities[i].AnimateMove(targetWorld, _moveDuration));
        }

        yield return new WaitForSeconds(_moveDuration);

        for (int i = 0; i < count; i++)
        {
            UpdateLogicalGrid(entities[i], targetPositions[i]);
        }

        UpdateRules();

        // Cek win/lose setelah semua entity selesai pindah
        for (int i = 0; i < count; i++)
        {
            CheckWinAndLoseConditions(entities[i], targetPositions[i]);
        }
    }

    /// <summary>
    /// Updates the dictionary grid without triggering animations.
    /// </summary>
    private void UpdateLogicalGrid(EntityBase entity, Vector2Int newPosition)
    {
        if (_grid.TryGetValue(entity.GridPosition, out var oldList))
            oldList.Remove(entity);

        entity.SetGridPosition(newPosition);

        if (!_grid.ContainsKey(newPosition)) _grid[newPosition] = new List<EntityBase>();
        _grid[newPosition].Add(entity);
    }

    /// <summary>
    /// Scans the grid for horizontal and vertical rules of three words (X IS Y).
    /// </summary>
    private void UpdateRules()
    {
        _activeRules.Clear();
        Vector2Int[] directions = { Vector2Int.right, Vector2Int.up };

        foreach (var kvp in _grid)
        {
            foreach (var dir in directions)
            {
                CheckRuleAt(kvp.Key, dir);
            }
        }

        ApplyVisualStates();
    }

    private void CheckRuleAt(Vector2Int startPos, Vector2Int direction)
    {
        EntityType? firstWord  = GetEntityTypeAt(startPos);
        EntityType? secondWord = GetEntityTypeAt(startPos + direction);
        EntityType? thirdWord  = GetEntityTypeAt(startPos + direction * 2);

        if (firstWord == null || secondWord == null || thirdWord == null) return;
        if (secondWord != EntityType.TEXT_IS) return;

        EntityType? subject    = ParseTextToEntity(firstWord.Value);
        PropertyType? property = ParseTextToProperty(thirdWord.Value);

        if (subject.HasValue && property.HasValue)
        {
            _activeRules.Add((subject.Value, property.Value));
        }
    }

    private void ApplyVisualStates()
    {
        foreach (var list in _grid.Values)
        {
            foreach (var entity in list)
            {
                bool isActive =
                    (entity.EntityType == EntityType.FLAG && _activeRules.Contains((EntityType.FLAG, PropertyType.WIN))) ||
                    (entity.EntityType == EntityType.BABA && _activeRules.Contains((EntityType.BABA, PropertyType.YOU))) ||
                    entity.EntityType.ToString().StartsWith("TEXT_");

                entity.SetVisualState(isActive);
            }
        }
    }

    private void CheckWinAndLoseConditions(EntityBase movedEntity, Vector2Int newPos)
    {
        bool isBabaRuleActive = _activeRules.Contains((EntityType.BABA, PropertyType.YOU));

        if (_isBabaActive && !isBabaRuleActive)
        {
            Debug.Log("Game Over: BABA IS YOU is broken!");
        }
        _isBabaActive = isBabaRuleActive;

        if (movedEntity is EntityPlayer && _activeRules.Contains((EntityType.FLAG, PropertyType.WIN)))
        {
            if (newPos == GetEntityPosition(EntityType.FLAG))
            {
                Debug.Log("Level Cleared: YOU reached WIN!");
            }
        }
    }

    private EntityType? GetEntityTypeAt(Vector2Int pos)
    {
        if (_grid.TryGetValue(pos, out var list) && list.Count > 0)
            return list[0].EntityType;
        return null;
    }

    private Vector2Int GetEntityPosition(EntityType type)
    {
        foreach (var kvp in _grid)
            foreach (var entity in kvp.Value)
                if (entity.EntityType == type) return kvp.Key;
        return new Vector2Int(-999, -999);
    }

    private EntityType? ParseTextToEntity(EntityType textType)
    {
        return textType switch
        {
            EntityType.TEXT_BABA => EntityType.BABA,
            EntityType.TEXT_FLAG => EntityType.FLAG,
            EntityType.TEXT_WALL => EntityType.WALL,
            _ => null
        };
    }

    private PropertyType? ParseTextToProperty(EntityType textType)
    {
        return textType switch
        {
            EntityType.TEXT_YOU  => PropertyType.YOU,
            EntityType.TEXT_STOP => PropertyType.STOP,
            EntityType.TEXT_WIN  => PropertyType.WIN,
            EntityType.TEXT_PUSH => PropertyType.PUSH,
            _ => null
        };
    }
}