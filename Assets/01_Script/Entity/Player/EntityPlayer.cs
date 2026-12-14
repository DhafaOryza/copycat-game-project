using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityPlayer : EntityBase
{
    [Header("Movement Settings")]
    [SerializeField] private bool _allowHoldToMove = true;
    [SerializeField] private float _holdRepeatDelay = 0.0f;

    [Header("Health Settings")]
    [SerializeField] private int _maxHealth = 5;

    [Header("References")]
    [SerializeField] private PlayerInteraction _interaction;
    [SerializeField] private PlayerWeapon _weapon; // Tambahan referensi senjata

    private bool _isMoving;
    private Vector2Int _activeDirection = Vector2Int.zero;
    private float _nextMoveTime;
    private int _currentHealth;

    public bool IsMoving => _isMoving;
    public bool IsDead { get; private set; }
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;

    protected override void Awake()
    {
        base.Awake();
        _currentHealth = _maxHealth;
        
        if (_interaction == null) _interaction = GetComponent<PlayerInteraction>();
        if (_weapon == null) _weapon = GetComponent<PlayerWeapon>();
    }

    private void Update()
    {
        if (IsDead) return;

        // Blokir gerakan saat memperbaiki atau membidik
        if ((_interaction != null && _interaction.IsRepairing) || 
            (_weapon != null && _weapon.IsAiming)) return;

        if (_isMoving || LevelManager.Instance == null) return;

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

    // ... (Sisa method TakeDamage, Die, MoveLockRoutine, ReadInput tetap sama)
    
    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        _currentHealth -= amount;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        if (TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;
        if (GameManager.Instance != null) GameManager.Instance.GameOver();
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
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)    return Vector2Int.up;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)  return Vector2Int.down;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)  return Vector2Int.left;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) return Vector2Int.right;
        return Vector2Int.zero;
    }
}