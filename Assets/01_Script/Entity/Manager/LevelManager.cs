using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central manager for the level. Parses rules, handles win/lose conditions,
/// and acts as the logical map for movement.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private float _gridSize = 1f;
    [SerializeField] private Vector2 _gridOrigin = new Vector2(0.5f, 0.5f);

    private Dictionary<Vector2Int, List<EntityBase>> _grid = new Dictionary<Vector2Int, List<EntityBase>>();
    private HashSet<(EntityType, PropertyType)> _activeRules = new HashSet<(EntityType, PropertyType)>();
    
    private bool _isBabaActive = true;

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
    /// Checks if a specific grid position is blocked by a STOP property.
    /// </summary>
    public bool IsBlocked(Vector2Int position)
    {
        if (!_grid.ContainsKey(position)) return false;
        
        foreach (EntityBase entity in _grid[position])
        {
            if (_activeRules.Contains((entity.EntityType, PropertyType.STOP))) return true;
        }
        return false;
    }

    /// <summary>
    /// Updates the logical position of an entity when it moves.
    /// </summary>
    public void MoveEntity(EntityBase entity, Vector2Int newPosition)
    {
        if (_grid.ContainsKey(entity.GridPosition))
        {
            _grid[entity.GridPosition].Remove(entity);
        }
        
        entity.SetGridPosition(newPosition);
        
        if (!_grid.ContainsKey(newPosition)) _grid[newPosition] = new List<EntityBase>();
        _grid[newPosition].Add(entity);

        UpdateRules();
        CheckWinAndLoseConditions(entity, newPosition);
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
                
                // Words are always bright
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
        // Check BABA IS YOU rule (Lose condition)
        bool isBabaRuleActive = _activeRules.Contains((EntityType.BABA, PropertyType.YOU));
        if (_isBabaActive && !isBabaRuleActive)
        {
            Debug.Log("Game Over: BABA IS YOU is broken!");
            // Implement Game Over UI or reload scene
        }
        _isBabaActive = isBabaRuleActive;

        // Check FLAG IS WIN rule (Win condition)
        if (movedEntity is EntityPlayer && _activeRules.Contains((EntityType.FLAG, PropertyType.WIN)))
        {
            if (newPos == GetEntityPosition(EntityType.FLAG))
            {
                Debug.Log("Level Cleared: YOU reached WIN!");
                // Implement Next Level or Win UI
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
            _ => null
        };
    }
}