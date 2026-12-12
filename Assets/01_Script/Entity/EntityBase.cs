using UnityEngine;

/// <summary>
/// Base class for all entities in the grid, including the player, physical objects, and text.
/// Holds shared data such as logical grid position and visual representation.
/// </summary>
public abstract class EntityBase : MonoBehaviour
{
    [SerializeField] private EntityType _entityType;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Vector2Int _gridPosition;

    public EntityType EntityType => _entityType;
    public Vector2Int GridPosition => _gridPosition;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    /// <summary>
    /// Sets the logical grid position of this entity.
    /// </summary>
    public void SetGridPosition(Vector2Int position)
    {
        _gridPosition = position;
    }

    /// <summary>
    /// Sets the visual brightness of the entity. Dimmed if rules are not active.
    /// </summary>
    public void SetVisualState(bool isActive)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = isActive ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
        }
    }
}