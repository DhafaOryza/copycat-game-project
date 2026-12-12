using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityPlayer : EntityBase
{
    private bool _isMoving;

    public bool IsMoving => _isMoving;

    private void Update()
    {
        if (_isMoving) return;

        Direction input = ReadInput();
        if (input == Direction.NONE) return;

        Vector2Int delta = ToVectorInt(input);
        
        // Meminta LevelManager untuk mengeksekusi pergerakan beserta dorongannya
        if (LevelManager.Instance.TryMove(this, delta))
        {
            _isMoving = true;
            // Unlock input setelah durasi gerak selesai
            Invoke(nameof(FinishMove), LevelManager.Instance.MoveDuration);
        }
    }

    private void FinishMove()
    {
        _isMoving = false;
    }

    private Direction ReadInput()
    {
        if (Keyboard.current == null) return Direction.NONE;
        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) return Direction.UP;
        if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame) return Direction.DOWN;
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame) return Direction.LEFT;
        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame) return Direction.RIGHT;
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