using System.Collections;
using System.Collections.Generic;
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
    [Tooltip("Jarak maksimal tali dalam satuan kotak Grid.")]
    [SerializeField] private int _maxTetherLength = 5;
    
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
    
    // Jejak jalur grid untuk visual tali
    private List<Vector2Int> _tetherPath = new List<Vector2Int>();

    public bool IsMoving => _isMoving;
    public float CurrentOxygen => _currentOxygen;
    public float MaxOxygen => _maxOxygenTime;
    public bool IsTethered { get; private set; }
    public bool IsDead { get; private set; }

    // Properti baru untuk membaca panjang tali saat ini
    public int CurrentRopeLength => _tetherPath.Count > 0 ? _tetherPath.Count - 1 : 0; 
    public int MaxRopeLength => _maxTetherLength;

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
        else
        {
            // Inisialisasi jalur tali: dari sumber oksigen ke posisi awal player
            _tetherPath.Add(_oxygenSource.GridPosition);
            if (GridPosition != _oxygenSource.GridPosition)
            {
                _tetherPath.Add(GridPosition);
            }
        }

        // Konfigurasi LineRenderer untuk gaya Grid (Kaku, siku 90 derajat)
        if (_lineRenderer != null)
        {
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.startWidth = 0.15f;
            _lineRenderer.endWidth = 0.15f;
            _lineRenderer.numCornerVertices = 0; 
            _lineRenderer.numCapVertices = 0;    
            _lineRenderer.textureMode = LineTextureMode.Tile; 
            _lineRenderer.sortingOrder = -1; 
        }
    }

    private void Update()
    {
        if (IsDead) return;

        HandleOxygenSystem();

        if (_isMoving) return;
        if (LevelManager.Instance == null) return;

        // Rekam pergerakan ke jalur tali
        UpdatePathHistory();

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

    private void UpdatePathHistory()
    {
        if (_oxygenSource == null || _tetherPath.Count == 0) return;

        Vector2Int currentPos = GridPosition;
        
        // Jika posisi saat ini sama dengan titik terakhir di jalur, abaikan
        if (currentPos == _tetherPath[_tetherPath.Count - 1]) return;

        // Cek apakah player mundur ke titik yang sudah ada di jalur (misal berputar balik)
        int existingIndex = _tetherPath.IndexOf(currentPos);
        if (existingIndex >= 0 && existingIndex < _tetherPath.Count - 1)
        {
            // Potong jalur setelah titik tersebut (tali menjadi pendek kembali)
            _tetherPath.RemoveRange(existingIndex + 1, _tetherPath.Count - existingIndex - 1);
        }
        else
        {
            // Tambahkan posisi baru ke ujung jalur
            _tetherPath.Add(currentPos);
        }
    }

    private void HandleOxygenSystem()
    {
        if (_oxygenSource == null) return;

        // LOGIKA BARU: Deteksi berdasarkan panjang jalur grid, bukan jarak lurus
        int usedRopeLength = CurrentRopeLength;
        IsTethered = usedRopeLength <= _maxTetherLength;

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
        if (_lineRenderer != null && _oxygenSource != null && _tetherPath.Count > 0)
        {
            // Jumlah titik = seluruh jalur + 1 (posisi animasi player saat ini)
            _lineRenderer.positionCount = _tetherPath.Count + 1;
            
            // Gambar dari titik-titik grid sebelumnya
            for (int i = 0; i < _tetherPath.Count; i++)
            {
                _lineRenderer.SetPosition(i, LevelManager.Instance.GridToWorldPosition(_tetherPath[i]));
            }
            
            // Titik terakhir mengikuti posisi player secara presisi (selama animasi bergerak)
            _lineRenderer.SetPosition(_tetherPath.Count, transform.position);
            
            // Ubah warna tali jika putus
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
        
        if (TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;
        if (_lineRenderer != null) _lineRenderer.enabled = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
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

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)    return Vector2Int.up;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)  return Vector2Int.down;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)  return Vector2Int.left;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) return Vector2Int.right;

        return Vector2Int.zero;
    }
}