using UnityEngine;

/// <summary>
/// Forces the entity's visual scale to perfectly match a 1x1 grid cell size,
/// and inversely scales the BoxCollider2D so it always occupies exactly 1 grid cell in world space.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class GridEntityScaler : MonoBehaviour
{
    [SerializeField] private float _targetGridSize = 1f;
    [SerializeField] private bool _adjustCollider = true;

    private void Awake()
    {
        ScaleToFitGrid();
    }

    /// <summary>
    /// Calculates the current world size of the sprite and scales the transform
    /// so its largest side matches the target grid size.
    /// </summary>
    private void ScaleToFitGrid()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null) return;

        // Get the size of the sprite in world units based on its PPU
        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        // Find the largest dimension to ensure it fits inside the grid
        float maxDimension = Mathf.Max(spriteSize.x, spriteSize.y);

        // Calculate the scale factor needed to make it exactly _targetGridSize
        float scaleFactor = _targetGridSize / maxDimension;

        // Apply the scale to the transform
        transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        // If enabled, adjust the BoxCollider2D so its world size remains 1x1
        if (_adjustCollider)
        {
            BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                // Inverse the scale factor to keep the collider at its intended size
                // (e.g., if scale is 0.5, collider size becomes 2 to counter it)
                boxCollider.size = new Vector2(1f / scaleFactor, 1f / scaleFactor);
            }
        }
    }
}