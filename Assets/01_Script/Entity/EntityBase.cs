using System.Collections;
using UnityEngine;

public abstract class EntityBase : MonoBehaviour
{
    [SerializeField] private EntityType _entityType;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Vector2Int _gridPosition;

    public EntityType EntityType => _entityType;
    public Vector2Int GridPosition => _gridPosition;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    public void SetGridPosition(Vector2Int position)
    {
        _gridPosition = position;
    }

    public void SetVisualState(bool isActive)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = isActive ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
        }
    }

    /// <summary>
    /// Animates the entity from its current position to the target world position.
    /// </summary>
    public IEnumerator AnimateMove(Vector2 targetWorldPos, float duration)
    {
        Vector2 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.position = Vector2.Lerp(startPos, targetWorldPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Force exact position to eliminate floating point errors
        transform.position = targetWorldPos;
    }
}