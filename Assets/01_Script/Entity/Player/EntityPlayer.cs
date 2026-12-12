using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityPlayer : EntityBase
{
    [Header("Movement Feel")]
    [Tooltip("Kalau true, tahan tombol untuk jalan terus tanpa harus tap berulang.")]
    [SerializeField] private bool _allowHoldToMove = true;

    [Tooltip("Jeda minimal antar langkah saat tombol ditahan (detik). 0 = langsung lanjut.")]
    [SerializeField] private float _holdRepeatDelay = 0.0f;

    private bool _isMoving;
    private Direction _activeDirection = Direction.NONE;
    private float _nextMoveTime;

    public bool IsMoving => _isMoving;

    private void Update()
    {
        // Jangan baca input saat animasi gerak sedang berjalan
        if (_isMoving) return;

        // Cegah NullReferenceException kalau LevelManager belum ada
        if (LevelManager.Instance == null) return;

        Direction input = ReadInput();

        if (input == Direction.NONE)
        {
            _activeDirection = Direction.NONE;
            return;
        }

        bool isNewDirection = input != _activeDirection;
        bool canRepeat = _allowHoldToMove && Time.time >= _nextMoveTime;

        if (!isNewDirection && !canRepeat) return;

        _activeDirection = input;
        _nextMoveTime = Time.time + _holdRepeatDelay;

        Vector2Int delta = ToVectorInt(input);
        if (LevelManager.Instance.TryMove(this, delta))
        {
            StartCoroutine(MoveLockRoutine());
        }
    }

    /// <summary>
    /// Lock input selama durasi animasi. Lebih reliable daripada Invoke karena
    /// berjalan di coroutine yang sama dengan lifecycle move.
    /// </summary>
    private IEnumerator MoveLockRoutine()
    {
        _isMoving = true;
        yield return new WaitForSeconds(LevelManager.Instance.MoveDuration);
        _isMoving = false;
    }

    private Direction ReadInput()
    {
        if (Keyboard.current == null) return Direction.NONE;

        // Pakai isPressed (bukan wasPressedThisFrame) supaya hold-to-move bekerja.
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)    return Direction.UP;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)  return Direction.DOWN;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)  return Direction.LEFT;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) return Direction.RIGHT;

        return Direction.NONE;
    }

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