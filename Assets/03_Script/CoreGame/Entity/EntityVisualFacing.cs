using UnityEngine;

public class EntityVisualFacing : MonoBehaviour
{
    public enum Direction
    {
        Right,
        Up,
        Left,
        Down
    }

    [Header("Visual Root")]
    [SerializeField] private Transform visualRoot;

    private Direction currentFacing = Direction.Right;
    public Direction CurrentFacing => currentFacing;

    /// <summary>
    /// Mengatur arah hadap secara manual.
    /// Right = 0°, Up = 90°, Left = 180°, Down = 270°
    /// </summary>
    public void SetFacing(Direction direction)
    {
        currentFacing = direction;

        if (visualRoot == null) return;

        float angle = direction switch
        {
            Direction.Right => 0f,
            Direction.Up => 90f,
            Direction.Left => 180f,
            Direction.Down => 270f,
            _ => 0f
        };

        visualRoot.localEulerAngles = new Vector3(0f, 0f, angle);
    }

    /// <summary>
    /// Menentukan arah hadap dari vektor arah gerak.
    /// Memilih sumbu dominan. Jika sama kuat (diagonal), mempertahankan arah sebelumnya.
    /// </summary>
    public void SetFacingFromMovement(Vector2 movementDirection)
    {
        float absX = Mathf.Abs(movementDirection.x);
        float absY = Mathf.Abs(movementDirection.y);

        // Jika tidak ada gerakan atau diagonal murni (absX == absY), pertahankan arah
        if (Mathf.Approximately(absX, absY))
        {
            return;
        }

        if (absX > absY)
        {
            SetFacing(movementDirection.x > 0 ? Direction.Right : Direction.Left);
        }
        else
        {
            SetFacing(movementDirection.y > 0 ? Direction.Up : Direction.Down);
        }
    }
}