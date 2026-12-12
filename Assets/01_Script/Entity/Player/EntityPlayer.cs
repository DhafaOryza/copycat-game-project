using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(LineRenderer))]
public class EntityPlayer : EntityBase
{
    [Header("Movement Feel")]
    [SerializeField] private bool _allowHoldToMove = true;
    [SerializeField] private float _holdRepeatDelay = 0.0f;

    [Header("Oxygen & Tether System")]
    [Tooltip("Jarak maksimal tali dalam satuan Grid.")]
    [SerializeField] private float _maxTetherLength = 5f;
    
    [Tooltip("Waktu (detik) maksimal oksigen.")]
    [SerializeField] private float _maxOxygenTime = 10f;
    
    [Tooltip("Kecepatan isi ulang oksigen saat berada dalam jangkauan tali.")]
    [SerializeField] private float _oxygenRefillRate = 2f;

    private bool _isMoving;
    private Vector2Int _activeDirection = Vector2Int.zero;
    private float _nextMoveTime;

    // State Oksigen
    private float _currentOxygen;
    private OxygenSource _oxygenSource;
    private LineRenderer _lineRenderer;

    // Public properties agar script UI bisa membaca status ini
    public bool IsMoving => _isMoving;
    public float CurrentOxygen => _currentOxygen;
    public float MaxOxygen => _maxOxygenTime;
    public bool IsTethered { get; private set; }
    public bool IsDead { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        _lineRenderer = GetComponent<LineRenderer>();
        _currentOxygen = _maxOxygenTime;
    }

    private void Start()
    {
        _oxygenSource = FindFirstObjectByType<OxygenSource>();
        if (_oxygenSource == null)
        {
            Debug.LogError("OxygenSource tidak ditemukan di Scene!");
        }

        if (_lineRenderer != null)
        {
            _lineRenderer.positionCount = 2;
            _lineRenderer.startWidth = 0.1f;
            _lineRenderer.endWidth = 0.1f;
            _lineRenderer.useWorldSpace = true;
        }
    }

    private void Update()
    {
        if (IsDead) return;

        HandleOxygenSystem();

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

    private void HandleOxygenSystem()
    {
        if (_oxygenSource == null) return;

        float gridDistance = Vector2.Distance(GridPosition, _oxygenSource.GridPosition);
        IsTethered = gridDistance <= _maxTetherLength;

        if (IsTethered)
        {
            if (_currentOxygen < _maxOxygenTime)
            {
                _currentOxygen += _oxygenRefillRate * Time.deltaTime;
                _currentOxygen = Mathf.Min(_currentOxygen, _maxOxygenTime);
            }
        }
        else
        {
            _currentOxygen -= Time.deltaTime;
            if (_currentOxygen <= 0f)
            {
                Die();
            }
        }

        UpdateTetherVisual();
    }

    private void UpdateTetherVisual()
    {
        if (_lineRenderer != null && _oxygenSource != null)
        {
            _lineRenderer.SetPosition(0, _oxygenSource.transform.position);
            _lineRenderer.SetPosition(1, transform.position);
            
            Color tetherColor = IsTethered ? Color.cyan : Color.red;
            _lineRenderer.startColor = tetherColor;
            _lineRenderer.endColor = tetherColor;
        }
    }

    private void Die()
    {
        IsDead = true;
        _currentOxygen = 0;
        Debug.Log("Player Mati: Kehabisan Oksigen!");
        
        // Nonaktifkan visual player, tapi jangan nonaktifkan GameObject utuh
        // agar script UI tetap bisa membaca status IsDead = true
        if (TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;
        if (_lineRenderer != null) _lineRenderer.enabled = false;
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