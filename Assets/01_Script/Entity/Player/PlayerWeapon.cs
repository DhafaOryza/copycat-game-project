using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _maxRange = 15f;

    [Header("Detection Layers")]
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _obstacleLayer;

    [Header("Dot Visuals")]
    [Tooltip("Assign a simple white circle or square sprite here")]
    [SerializeField] private Sprite _dotSprite; 
    [SerializeField] private float _dotSpacing = 0.4f;
    [SerializeField] private int _maxDotsPerDirection = 30;
    [SerializeField] private float _dotScale = 0.15f;

    [Header("Colors")]
    [SerializeField] private Color _idleAimColor = new Color(1f, 0.5f, 0.5f, 0.5f);
    [SerializeField] private Color _activeAimColor = Color.red;
    [SerializeField] private Color _shootColor = Color.yellow;

    private EntityPlayer _player;
    private bool _isAiming;
    private int _selectedDirectionIndex = 0;
    
    // Array untuk menyimpan semua titik (8 arah * maxDots)
    private SpriteRenderer[,] _aimDots;
    private Transform _dotsContainer;

    // 8 Arah Mata Angin
    private readonly Vector2Int[] _directions = new Vector2Int[]
    {
        new Vector2Int(0, 1),   // N
        new Vector2Int(1, 1),   // NE
        new Vector2Int(1, 0),   // E
        new Vector2Int(1, -1),  // SE
        new Vector2Int(0, -1),  // S
        new Vector2Int(-1, -1), // SW
        new Vector2Int(-1, 0),  // W
        new Vector2Int(-1, 1)   // NW
    };

    public bool IsAiming => _isAiming;

    private void Awake()
    {
        _player = GetComponent<EntityPlayer>();
        GenerateDotPool();
    }

    private void Start()
    {
        SetAimDotsActive(false);
    }

    private void Update()
    {
        if (_player == null || _player.IsDead) return;

        HandleWeaponInput();

        if (_isAiming)
        {
            UpdateAiming();
        }
    }

    /// <summary>
    /// Generates a pool of dot sprites at runtime for the 8 compass directions.
    /// </summary>
    private void GenerateDotPool()
    {
        if (_dotSprite == null)
        {
            Debug.LogError("Dot Sprite is missing! Please assign one in the Inspector.");
            return;
        }

        _dotsContainer = new GameObject("AimDotsContainer").transform;
        _dotsContainer.SetParent(transform);
        _dotsContainer.localPosition = Vector3.zero;

        _aimDots = new SpriteRenderer[8, _maxDotsPerDirection];

        for (int dir = 0; dir < 8; dir++)
        {
            for (int i = 0; i < _maxDotsPerDirection; i++)
            {
                GameObject dotObj = new GameObject($"Dot_{dir}_{i}");
                dotObj.transform.SetParent(_dotsContainer);
                
                SpriteRenderer sr = dotObj.AddComponent<SpriteRenderer>();
                sr.sprite = _dotSprite;
                sr.sortingOrder = -1; // Render BELOW the player (Player default is 0)
                
                // Scale dot based on inspector setting
                dotObj.transform.localScale = new Vector3(_dotScale, _dotScale, 1f);
                
                _aimDots[dir, i] = sr;
            }
        }
    }

    private void HandleWeaponInput()
    {
        if (Keyboard.current == null || Mouse.current == null) return;

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            _isAiming = !_isAiming;
            SetAimDotsActive(_isAiming);
        }

        if (_isAiming && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    /// <summary>
    /// Updates the positions and colors of the dots based on mouse position and raycasts.
    /// </summary>
    private void UpdateAiming()
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 diff = mouseWorldPos - (Vector2)transform.position;

        // Calculate closest of the 8 directions
        float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;
        _selectedDirectionIndex = Mathf.RoundToInt(angle / 45f) % 8;

        LayerMask combinedMask = _enemyLayer | _obstacleLayer;

        for (int dir = 0; dir < 8; dir++)
        {
            Vector2 dirVector = new Vector2(_directions[dir].x, _directions[dir].y).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dirVector, _maxRange, combinedMask);
            
            float maxDistance = hit.collider != null ? hit.distance : _maxRange;

            for (int i = 0; i < _maxDotsPerDirection; i++)
            {
                SpriteRenderer dot = _aimDots[dir, i];
                float dist = (i + 1) * _dotSpacing; // Distance from player

                if (dist < maxDistance)
                {
                    dot.gameObject.SetActive(true);
                    // Place dot along the direction
                    dot.transform.position = (Vector2)transform.position + (dirVector * dist);
                    
                    // Color logic
                    if (dir == _selectedDirectionIndex)
                        dot.color = _activeAimColor;
                    else
                        dot.color = _idleAimColor;
                }
                else
                {
                    dot.gameObject.SetActive(false);
                }
            }
        }
    }

    private void Shoot()
    {
        Vector2 dir = new Vector2(_directions[_selectedDirectionIndex].x, _directions[_selectedDirectionIndex].y).normalized;
        LayerMask combinedMask = _enemyLayer | _obstacleLayer;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, _maxRange, combinedMask);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out EntityEnemy enemy))
            {
                enemy.TakeDamage(_damage);
            }
        }

        StartCoroutine(ShootFeedbackRoutine());
    }

    private IEnumerator ShootFeedbackRoutine()
    {
        // Flash the selected direction to yellow
        for (int i = 0; i < _maxDotsPerDirection; i++)
        {
            SpriteRenderer dot = _aimDots[_selectedDirectionIndex, i];
            if (dot.gameObject.activeSelf)
            {
                dot.color = _shootColor;
            }
        }

        yield return new WaitForSeconds(0.1f);
        
        // Exit aim mode
        _isAiming = false;
        SetAimDotsActive(false);
    }

    private void SetAimDotsActive(bool active)
    {
        if (_aimDots == null) return;
        
        foreach (var dot in _aimDots)
        {
            if (dot != null) dot.gameObject.SetActive(active);
        }
    }
}