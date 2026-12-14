using System.Collections;
using UnityEngine;

public class EntityEnemy : EntityBase
{
    [Header("Enemy Settings")]
    [SerializeField] private float _moveInterval = 0.5f;
    [SerializeField] private int _maxHealth = 3;

    [Header("Attack Settings")]
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackCooldown = 1f;

    [Header("Detection Settings")]
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private float _detectionRadius = 20f;

    private EntityPlayer _targetPlayer;
    private bool _isMoving;
    private float _nextMoveTime;
    private float _nextAttackTime;
    private int _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    private void Update()
    {
        if (_currentHealth <= 0) return;

        DetectPlayer();

        if (_targetPlayer == null || _targetPlayer.IsDead) return;

        int gridDistance = Mathf.Abs(GridPosition.x - _targetPlayer.GridPosition.x) + 
                           Mathf.Abs(GridPosition.y - _targetPlayer.GridPosition.y);

        if (gridDistance <= 1)
        {
            TryAttack();
        }
        else
        {
            TryChase();
        }
    }

    /// <summary>
    /// Handles taking damage from the player's weapon.
    /// </summary>
    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        Debug.Log($"Enemy took {amount} damage. HP left: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Remove from grid logic if necessary, or just destroy
        if (LevelManager.Instance != null)
        {
            // Note: If you have a method in LevelManager to remove entities, call it here.
        }
        Destroy(gameObject);
    }

    // ... (Sisa method DetectPlayer, TryChase, TryAttack, dll tetap sama seperti sebelumnya)
    // [Sertakan method GetChaseDirection, GetAlternativeDirection, MoveLockRoutine, OnDrawGizmosSelected yang lama]
    
    private void DetectPlayer()
    {
        if (_targetPlayer == null || _targetPlayer.IsDead)
        {
            _targetPlayer = FindAnyObjectByType<EntityPlayer>();
        }

        if (_targetPlayer == null)
            return;

        if (_detectionRadius > 0f)
        {
            float sqrDistance = ((Vector2)_targetPlayer.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (sqrDistance > _detectionRadius * _detectionRadius)
            {
                _targetPlayer = null;
            }
        }
    }

    private void TryChase()
    {
        if (_isMoving || LevelManager.Instance == null) return;

        if (Time.time >= _nextMoveTime)
        {
            Vector2Int direction = GetChaseDirection();
            if (direction != Vector2Int.zero)
            {
                if (LevelManager.Instance.TryMove(this, direction))
                {
                    StartCoroutine(MoveLockRoutine());
                }
                else
                {
                    Vector2Int alternativeDir = GetAlternativeDirection(direction);
                    if (alternativeDir != Vector2Int.zero && LevelManager.Instance.TryMove(this, alternativeDir))
                    {
                        StartCoroutine(MoveLockRoutine());
                    }
                }
            }
        }
    }

    private void TryAttack()
    {
        if (Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + _attackCooldown;
            _targetPlayer.TakeDamage(_attackDamage);
        }
    }

    private Vector2Int GetChaseDirection()
    {
        Vector2Int diff = _targetPlayer.GridPosition - GridPosition;

        if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
            return new Vector2Int((int)Mathf.Sign(diff.x), 0);
        else if (Mathf.Abs(diff.y) > 0)
            return new Vector2Int(0, (int)Mathf.Sign(diff.y));
        else if (Mathf.Abs(diff.x) > 0)
            return new Vector2Int((int)Mathf.Sign(diff.x), 0);

        return Vector2Int.zero;
    }

    private Vector2Int GetAlternativeDirection(Vector2Int primaryDir)
    {
        Vector2Int diff = _targetPlayer.GridPosition - GridPosition;

        if (primaryDir.x != 0 && diff.y != 0)
            return new Vector2Int(0, (int)Mathf.Sign(diff.y));
        else if (primaryDir.y != 0 && diff.x != 0)
            return new Vector2Int((int)Mathf.Sign(diff.x), 0);

        return Vector2Int.zero;
    }

    private IEnumerator MoveLockRoutine()
    {
        _isMoving = true;
        _nextMoveTime = Time.time + _moveInterval;
        yield return new WaitForSeconds(LevelManager.Instance.MoveDuration);
        _isMoving = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}