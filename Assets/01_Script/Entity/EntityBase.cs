using System.Collections;
using UnityEngine;

public abstract class EntityBase : MonoBehaviour
{
    [SerializeField] private EntityType _entityType;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Vector2Int _gridPosition;
    private Rigidbody2D _rb;

    public EntityType EntityType => _entityType;
    public Vector2Int GridPosition => _gridPosition;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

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

        if (duration <= 0f)
        {
            SetWorldPosition(targetWorldPos);
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            Vector2 current = Vector2.Lerp(startPos, targetWorldPos, t);
            SetWorldPosition(current);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Force exact position to eliminate floating point errors
        SetWorldPosition(targetWorldPos);
    }

    /// <summary>
    /// Sets the world position on both Transform and Rigidbody2D so the physics
    /// engine doesn't snap the object back to the previous position.
    /// </summary>
    protected void SetWorldPosition(Vector2 position)
    {
        transform.position = position;

        if (_rb != null && _rb.bodyType == RigidbodyType2D.Kinematic)
        {
            _rb.position = position;
        }
    }
}