using System;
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

    public Direction GetDirectionToTarget(int dx, int dy)
    {
        int absX = Mathf.Abs(dx);
        int absY = Mathf.Abs(dy);

        if (absX > absY)
            return dx > 0 ? Direction.Right : Direction.Left;

        if (absY > absX)
            return dy > 0 ? Direction.Up : Direction.Down;

        if (dx > 0 && currentFacing == Direction.Right) return Direction.Right;
        if (dx < 0 && currentFacing == Direction.Left) return Direction.Left;
        if (dy > 0 && currentFacing == Direction.Up) return Direction.Up;
        if (dy < 0 && currentFacing == Direction.Down) return Direction.Down;

        return dx > 0 ? Direction.Right : Direction.Left;
    }

    /// <summary>
    /// Menentukan arah hadap dari vektor arah gerak.
    /// Memilih sumbu dominan. Jika sama kuat (diagonal), mempertahankan arah sebelumnya.
    /// </summary>
    public void SetFacingFromMovement(Vector2 movementDirection)
    {
        int dx = Mathf.RoundToInt(movementDirection.x);
        int dy = Mathf.RoundToInt(movementDirection.y);

        if (dx == 0 && dy == 0) return;

        Direction bestDirection = GetDirectionToTarget(dx, dy);
        SetFacing(bestDirection);
    }
}