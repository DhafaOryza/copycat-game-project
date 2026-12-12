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

    private Dictionary<Vector2Int, List<EntityBase>> _grid = new Dictionary<Vector2Int, List<EntityBase>>();
    private HashSet<(EntityType, PropertyType)> _activeRules = new HashSet<(EntityType, PropertyType)>();
    
    private bool _isBabaActive = true;

    public float MoveDuration => _moveDuration;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        InitializeGrid();
        UpdateRules();
    }

    /// <summary>
    /// Converts a world position to a logical 2D grid coordinate.
    /// </summary>
    public Vector2Int WorldToGridPosition(Vector2 worldPosition)
    {
        int x = Mathf.RoundToInt((worldPosition.x - _gridOrigin.x) / _gridSize);
        int y = Mathf.RoundToInt((worldPosition.y - _gridOrigin.y) / _gridSize);
        return new Vector2Int(x, y);
    }

    /// <summary>
    /// Converts a logical 2D grid coordinate back to a world position.
    /// </summary>
    public Vector2 GridToWorldPosition(Vector2Int gridPosition)
    {
        return new Vector2(_gridOrigin.x + gridPosition.x * _gridSize, _gridOrigin.y + gridPosition.y * _gridSize);
    }

    /// <summary>
    /// Registers all entities in the scene into the logical grid dictionary.
    /// </summary>
    private void InitializeGrid()
    {
        EntityBase[] entities = FindObjectsByType<EntityBase>(FindObjectsSortMode.None);
        foreach (EntityBase entity in entities)
        {
            Vector2Int pos = WorldToGridPosition(entity.transform.position);
            entity.SetGridPosition(pos);
            
            if (!_grid.ContainsKey(pos)) _grid[pos] = new List<EntityBase>();
            _grid[pos].Add(entity);
        }
    }

    /// <summary>
    /// Handles the movement request. Checks for pushes and executes them synchronously.
    /// </summary>
    public bool TryMove(EntityBase entity, Vector2Int direction)
    {
        List<EntityBase> entitiesToMove = new List<EntityBase>();
        List<Vector2Int> targetPositions = new List<Vector2Int>();

        if (CheckPath(entity, direction, entitiesToMove, targetPositions))
        {
            StartCoroutine(ExecuteMove(entitiesToMove, targetPositions));
            return true;
        }
        return false;
    }

    /// <summary>
    /// Recursively checks the target cell. If an entity is PUSHable, it adds it to the move list.
    /// </summary>
    private bool CheckPath(EntityBase currentEntity, Vector2Int direction, List<EntityBase> entitiesToMove, List<Vector2Int> targetPositions)
    {
        Vector2Int targetPos = currentEntity.GridPosition + direction;

        if (_grid.TryGetValue(targetPos, out var entitiesAtTarget))
        {
            foreach (var targetEntity in entitiesAtTarget)
            {
                // If blocked by STOP, move is invalid
                if (_activeRules.Contains((targetEntity.EntityType, PropertyType.STOP)))
                    return false;

                // If target is PUSHable, recursively check the next space
                if (_activeRules.Contains((targetEntity.EntityType, PropertyType.PUSH)))
                {
                    if (entitiesToMove.Contains(targetEntity)) continue; // Prevent infinite loops
                    
                    entitiesToMove.Add(targetEntity);
                    if (!CheckPath(targetEntity, direction, entitiesToMove, targetPositions))
                        return false;
                }
                else
                {
                    // Entity exists at target position but is neither STOP nor PUSHable
                    // This blocks the movement (cannot push, cannot enter)
                    return false;
                }
            }
        }

        if (!entitiesToMove.Contains(currentEntity))
        {
            entitiesToMove.Add(currentEntity);
            targetPositions.Add(targetPos);
        }
        
        return true;
    }

    /// <summary>
    /// Animates all gathered entities simultaneously.
    /// </summary>
    private IEnumerator ExecuteMove(List<EntityBase> entities, List<Vector2Int> targetPositions)
    {
        for (int i = 0; i < entities.Count; i++)
        {
            Vector2 targetWorld = GridToWorldPosition(targetPositions[i]);
            StartCoroutine(entities[i].AnimateMove(targetWorld, _moveDuration));
        }

        yield return new WaitForSeconds(_moveDuration);

        for (int i = 0; i < entities.Count; i++)
        {
            UpdateLogicalGrid(entities[i], targetPositions[i]);
        }

        UpdateRules();
        
        // Cek kondisi menang/kalah setelah semua bergerak
        foreach(var entity in entities)
        {
            CheckWinAndLoseConditions(entity, entity.GridPosition);
        }
    }

    /// <summary>
    /// Updates the dictionary grid without triggering animations.
    /// </summary>
    private void UpdateLogicalGrid(EntityBase entity, Vector2Int newPosition)
    {
        if (_grid.ContainsKey(entity.GridPosition))
            _grid[entity.GridPosition].Remove(entity);
        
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
            Vector2Int startPos = kvp.Key;
            foreach (var dir in directions)
            {
                CheckRuleAt(startPos, dir);
            }
        }

        ApplyVisualStates();
    }

    /// <summary>
    /// Checks if a sequence of words forms a valid rule starting at a specific position.
    /// </summary>
    private void CheckRuleAt(Vector2Int startPos, Vector2Int direction)
    {
        EntityType? firstWord = GetEntityTypeAt(startPos);
        EntityType? secondWord = GetEntityTypeAt(startPos + direction);
        EntityType? thirdWord = GetEntityTypeAt(startPos + direction * 2);

        if (firstWord == null || secondWord == null || thirdWord == null) return;

        if (secondWord == EntityType.TEXT_IS)
        {
            EntityType? subject = ParseTextToEntity(firstWord.Value);
            PropertyType? property = ParseTextToProperty(thirdWord.Value);

            if (subject.HasValue && property.HasValue)
            {
                _activeRules.Add((subject.Value, property.Value));
            }
        }
    }

    /// <summary>
    /// Updates the visual brightness of objects based on active rules.
    /// </summary>
    private void ApplyVisualStates()
    {
        foreach (var list in _grid.Values)
        {
            foreach (var entity in list)
            {
                bool isActive = false;
                
                if (entity.EntityType == EntityType.FLAG && _activeRules.Contains((EntityType.FLAG, PropertyType.WIN))) isActive = true;
                if (entity.EntityType == EntityType.BABA && _activeRules.Contains((EntityType.BABA, PropertyType.YOU))) isActive = true;
                
                if (entity.EntityType.ToString().StartsWith("TEXT_")) isActive = true;

                entity.SetVisualState(isActive);
            }
        }
    }

    /// <summary>
    /// Handles win and lose conditions after a movement occurs.
    /// </summary>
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

    /// <summary>
    /// Retrieves the EntityType at a specific grid coordinate.
    /// </summary>
    private EntityType? GetEntityTypeAt(Vector2Int pos)
    {
        if (_grid.TryGetValue(pos, out var list) && list.Count > 0)
            return list[0].EntityType; 
        return null;
    }

    /// <summary>
    /// Finds the grid position of a specific entity type.
    /// </summary>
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
            EntityType.TEXT_YOU => PropertyType.YOU,
            EntityType.TEXT_STOP => PropertyType.STOP,
            EntityType.TEXT_WIN => PropertyType.WIN,
            EntityType.TEXT_PUSH => PropertyType.PUSH,
            _ => null
        };
    }
}