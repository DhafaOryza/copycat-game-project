using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OxygenSource : EntityBase
{
    [Header("Oxygen Settings")]
    [SerializeField] private int _maxTetherLength = 5;
    [SerializeField] private float _maxOxygenTime = 10f;
    [SerializeField] private float _oxygenRefillRate = 2f;

    [Header("Detection Settings")]
    [SerializeField] private LayerMask _playerLayer;

    [Header("Visual Settings")]
    [SerializeField] private float _tetherWidth = 0.15f;
    [SerializeField] private Color _safeColor = Color.cyan;
    [SerializeField] private Color _dangerColor = Color.red;

    private EntityPlayer _player;
    private LineRenderer _lineRenderer;
    private List<Vector2Int> _tetherPath = new List<Vector2Int>();
    private float _currentOxygen;
    private bool _isTethered;

    public float CurrentOxygen => _currentOxygen;
    public float MaxOxygen => _maxOxygenTime;
    public bool IsTethered => _isTethered;
    public int CurrentRopeLength => _tetherPath.Count > 0 ? _tetherPath.Count - 1 : 0;

    protected override void Awake()
    {
        base.Awake();
        _lineRenderer = GetComponent<LineRenderer>();
        _currentOxygen = _maxOxygenTime;
    }

    private void Start()
    {
        FindPlayer();
        SetupLineRenderer();
    }

    private void Update()
    {
        if (_player == null || _player.IsDead) return;

        HandleOxygenSystem();
        UpdatePathHistory();
        UpdateTetherVisual();
    }

    /// <summary>
    /// Finds the player dynamically using a LayerMask. Requires the player to have a Collider2D.
    /// </summary>
    private void FindPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 100f, _playerLayer);
        
        if (hit != null && hit.TryGetComponent(out EntityPlayer player))
        {
            _player = player;
        }
        else
        {
            // Fallback if Layer detection fails (e.g., player is too far at spawn)
            _player = FindFirstObjectByType<EntityPlayer>();
        }

        if (_player == null)
        {
            Debug.LogError("Player not found! Ensure Player has a Collider2D and correct Layer.");
            return;
        }

        _tetherPath.Add(GridPosition);
        if (GridPosition != _player.GridPosition)
        {
            _tetherPath.Add(_player.GridPosition);
        }
    }

    private void SetupLineRenderer()
    {
        if (_lineRenderer == null) return;

        _lineRenderer.useWorldSpace = true;
        _lineRenderer.startWidth = _tetherWidth;
        _lineRenderer.endWidth = _tetherWidth;
        _lineRenderer.numCornerVertices = 0;
        _lineRenderer.numCapVertices = 0;
        _lineRenderer.textureMode = LineTextureMode.Tile;
        _lineRenderer.sortingOrder = -1;
    }

    private void HandleOxygenSystem()
    {
        _isTethered = CurrentRopeLength <= _maxTetherLength;

        if (_isTethered)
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
                _currentOxygen = 0f;
                _player.Die();
            }
        }
    }

    private void UpdatePathHistory()
    {
        if (_tetherPath.Count == 0) return;

        Vector2Int currentPos = _player.GridPosition;
        if (currentPos == _tetherPath[_tetherPath.Count - 1]) return;

        int existingIndex = _tetherPath.IndexOf(currentPos);
        if (existingIndex >= 0 && existingIndex < _tetherPath.Count - 1)
        {
            _tetherPath.RemoveRange(existingIndex + 1, _tetherPath.Count - existingIndex - 1);
        }
        else
        {
            _tetherPath.Add(currentPos);
        }
    }

    private void UpdateTetherVisual()
    {
        if (_lineRenderer == null || _tetherPath.Count == 0) return;

        _lineRenderer.positionCount = _tetherPath.Count + 1;
        
        for (int i = 0; i < _tetherPath.Count; i++)
        {
            _lineRenderer.SetPosition(i, LevelManager.Instance.GridToWorldPosition(_tetherPath[i]));
        }
        
        _lineRenderer.SetPosition(_tetherPath.Count, _player.transform.position);
        
        Color tetherColor = _isTethered ? _safeColor : _dangerColor;
        _lineRenderer.startColor = tetherColor;
        _lineRenderer.endColor = tetherColor;
    }
}