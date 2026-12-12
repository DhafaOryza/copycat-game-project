using System.Collections;
using UnityEngine;

public abstract class EntityBase : MonoBehaviour
{
    private Vector2Int _gridPosition;
    private Rigidbody2D _rb;

    public Vector2Int GridPosition => _gridPosition;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void SetGridPosition(Vector2Int position)
    {
        _gridPosition = position;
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
            SetWorldPosition(Vector2.Lerp(startPos, targetWorldPos, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Snap exact supaya tidak ada floating point drift
        SetWorldPosition(targetWorldPos);
    }

    /// <summary>
    /// Sync ke Transform sekaligus Rigidbody2D agar physics step tidak
    /// "menarik balik" object ke posisi sebelumnya.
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