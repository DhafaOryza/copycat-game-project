using System.Collections;
using UnityEngine;

/// <summary>
/// Handles grid-based movement for the player entity.
/// Uses coroutines to smoothly interpolate between cells while locking input during transit.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class GridMovement : MonoBehaviour
{
    [SerializeField] private float _gridSize = 1f;
    [SerializeField] private float _moveDuration = 0.15f;
    [SerializeField] private LayerMask _obstacleLayer;

    private Rigidbody2D _rigidbody;
    private bool _isMoving;

    public float GridSize => _gridSize;
    public float MoveDuration => _moveDuration;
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
    /// Reads directional input from the keyboard.
    /// Returns NONE when no movement key was pressed on this frame.
    /// </summary>
    private Direction ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) return Direction.UP;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) return Direction.DOWN;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) return Direction.LEFT;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) return Direction.RIGHT;
        return Direction.NONE;
    }

    /// <summary>
    /// Attempts to move the player one cell toward the given direction.
    /// Calculates the exact grid center first to prevent floating-point drift accumulation.
    /// </summary>
    private void AttemptMove(Direction direction)
    {
        Vector2 delta = ToVector(direction);
        
        // 1. Dapatkan titik tengah grid yang paling presisi dari posisi saat ini
        float halfGrid = _gridSize * 0.5f;
        Vector2 exactStartPosition = new Vector2(
            Mathf.Round((_rigidbody.position.x - halfGrid) / _gridSize) * _gridSize + halfGrid,
            Mathf.Round((_rigidbody.position.y - halfGrid) / _gridSize) * _gridSize + halfGrid
        );

        // 2. Hitung target berdasarkan posisi presisi tadi
        Vector2 targetPosition = exactStartPosition + delta * _gridSize;

        if (IsBlocked(targetPosition)) return;

        // 3. Kirim posisi awal yang sudah presisi ke Coroutine
        StartCoroutine(MoveRoutine(exactStartPosition, targetPosition));
    }

    /// <summary>
    /// Interpolates the rigidbody position from its current cell to the target cell over the move duration.
    /// Input is locked while this routine runs to enforce one move per key press.
    /// </summary>
    private IEnumerator MoveRoutine(Vector2 startPosition, Vector2 targetPosition)
    {
        _isMoving = true;

        float elapsed = 0f;

        while (elapsed < _moveDuration)
        {
            _rigidbody.MovePosition(Vector2.Lerp(startPosition, targetPosition, elapsed / _moveDuration));
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Force final position to eliminate floating-point drift perfectly
        _rigidbody.position = targetPosition;
        transform.position = targetPosition; 

        _isMoving = false;
    }

    /// <summary>
    /// Checks if the given world position is occupied by an obstacle on the configured layer.
    /// The overlap box is slightly smaller than the cell size to prevent edge false positives.
    /// </summary>
    private bool IsBlocked(Vector2 targetPosition)
    {
        Collider2D hit = Physics2D.OverlapBox(
            targetPosition,
            Vector2.one * (_gridSize * 0.9f),
            0f,
            _obstacleLayer
        );
        return hit != null;
    }

    /// <summary>
    /// Aligns the current transform position to the nearest grid cell center.
    /// Called once on startup to guarantee the player begins on-grid.
    /// </summary>
    private void SnapToGrid()
    {
        Vector2 position = _rigidbody.position;
        
        // Calculate the offset to snap to the center of the tile (e.g., 0.5, 1.5, 2.5)
        float halfGrid = _gridSize * 0.5f;

        Vector2 snapped = new Vector2(
            Mathf.Round((position.x - halfGrid) / _gridSize) * _gridSize + halfGrid,
            Mathf.Round((position.y - halfGrid) / _gridSize) * _gridSize + halfGrid
        );
        
        _rigidbody.position = snapped;
        transform.position = snapped;
    }

    /// <summary>
    /// Converts a Direction enum value into a unit Vector2.
    /// </summary>
    private static Vector2 ToVector(Direction direction)
    {
        return direction switch
        {
            Direction.UP    => Vector2.up,
            Direction.DOWN  => Vector2.down,
            Direction.LEFT  => Vector2.left,
            Direction.RIGHT => Vector2.right,
            _               => Vector2.zero
        };
    }
}