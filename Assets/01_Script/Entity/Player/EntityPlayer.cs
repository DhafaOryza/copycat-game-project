using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles grid-based movement specifically for the player entity.
/// Uses coroutines to smoothly interpolate between cells while locking input during transit.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EntityPlayer : EntityBase
{
    [SerializeField] private float _moveDuration = 0.15f;
    [SerializeField] private float _gridSize = 1f;

    private Rigidbody2D _rigidbody;
    private bool _isMoving;

    public bool IsMoving => _isMoving;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        SnapToGrid();
    }

    private void Update()
    {
        if (_isMoving) return;

        Direction input = ReadInput();
        if (input == Direction.NONE) return;

        AttemptMove(input);
    }

    /// <summary>
    /// Reads directional input from the new Input System.
    /// Returns NONE when no movement key was pressed on this frame.
    /// </summary>
    private Direction ReadInput()
    {
        if (Keyboard.current == null) return Direction.NONE;

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) return Direction.UP;
        if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame) return Direction.DOWN;
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame) return Direction.LEFT;
        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame) return Direction.RIGHT;
        
        return Direction.NONE;
    }

    /// <summary>
    /// Attempts to move the player one cell toward the given direction.
    /// Calculates the exact grid center first to prevent floating-point drift accumulation.
    /// </summary>
    private void AttemptMove(Direction direction)
    {
        Vector2Int delta = ToVectorInt(direction);
        Vector2Int targetGridPos = GridPosition + delta;

        // Query LevelManager instead of Physics2D to check for STOP properties
        if (LevelManager.Instance.IsBlocked(targetGridPos)) return;

        Vector2 exactStartPos = LevelManager.Instance.GridToWorldPosition(GridPosition);
        Vector2 targetWorldPos = LevelManager.Instance.GridToWorldPosition(targetGridPos);

        StartCoroutine(MoveRoutine(exactStartPos, targetWorldPos, targetGridPos));
    }

    /// <summary>
    /// Interpolates the rigidbody position from its current cell to the target cell over the move duration.
    /// Input is locked while this routine runs to enforce one move per key press.
    /// </summary>
    private IEnumerator MoveRoutine(Vector2 startPos, Vector2 targetPos, Vector2Int targetGridPos)
    {
        _isMoving = true;
        float elapsed = 0f;

        while (elapsed < _moveDuration)
        {
            _rigidbody.MovePosition(Vector2.Lerp(startPos, targetPos, elapsed / _moveDuration));
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Force final position to eliminate floating-point drift perfectly
        _rigidbody.position = targetPos;
        transform.position = targetPos;

        // Update logical position in the manager AFTER visual movement finishes
        LevelManager.Instance.MoveEntity(this, targetGridPos);

        _isMoving = false;
    }

    /// <summary>
    /// Aligns the current transform position to the nearest grid cell center on startup.
    /// </summary>
    private void SnapToGrid()
    {
        Vector2 startPos = LevelManager.Instance.GridToWorldPosition(GridPosition);
        _rigidbody.position = startPos;
        transform.position = startPos;
    }

    /// <summary>
    /// Converts a Direction enum value into a 2D integer vector for grid calculation.
    /// </summary>
    private static Vector2Int ToVectorInt(Direction direction)
    {
        return direction switch
        {
            Direction.UP    => Vector2Int.up,
            Direction.DOWN  => Vector2Int.down,
            Direction.LEFT  => Vector2Int.left,
            Direction.RIGHT => Vector2Int.right,
            _               => Vector2Int.zero
        };
    }
}