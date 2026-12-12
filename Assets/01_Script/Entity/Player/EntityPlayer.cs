using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityPlayer : EntityBase
{
    [Header("Movement Feel")]
    [Tooltip("Kalau true, tahan tombol untuk jalan terus tanpa harus tap berulang.")]
    [SerializeField] private bool _allowHoldToMove = true;

    [Tooltip("Jeda minimal antar langkah saat tombol ditahan (detik).")]
    [SerializeField] private float _holdRepeatDelay = 0.0f;

    private bool _isMoving;
    private Vector2Int _activeDirection = Vector2Int.zero;
    private float _nextMoveTime;

    public bool IsMoving => _isMoving;

    private void Update()
    {
        if (_isMoving) return;
        if (LevelManager.Instance == null) return;

        Vector2Int input = ReadInput();

        if (input == Vector2Int.zero)
        {
            _activeDirection = Vector2Int.zero;
            return;
        }

        bool isNewDirection = input != _activeDirection;
        bool canRepeat = _allowHoldToMove && Time.time >= _nextMoveTime;

        if (!isNewDirection && !canRepeat) return;

        _activeDirection = input;
        _nextMoveTime = Time.time + _holdRepeatDelay;

        if (LevelManager.Instance.TryMove(this, input))
        {
            StartCoroutine(MoveLockRoutine());
        }
    }

    private IEnumerator MoveLockRoutine()
    {
        _isMoving = true;
        yield return new WaitForSeconds(LevelManager.Instance.MoveDuration);
        _isMoving = false;
    }

    private Vector2Int ReadInput()
    {
        if (Keyboard.current == null) return Vector2Int.zero;

        // isPressed (bukan wasPressedThisFrame) supaya hold-to-move bekerja.
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)    return Vector2Int.up;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)  return Vector2Int.down;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)  return Vector2Int.left;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) return Vector2Int.right;

        return Vector2Int.zero;
    }
}