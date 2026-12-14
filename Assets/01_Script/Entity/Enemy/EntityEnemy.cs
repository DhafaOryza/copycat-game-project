using System.Collections;
using UnityEngine;

public class EntityEnemy : EntityBase
{
    [Header("Enemy Settings")]
    [SerializeField] private float _moveInterval = 0.5f;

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

    private void Update()
    {
        DetectPlayer();

        if (_targetPlayer == null || _targetPlayer.IsDead) return;

        // Calculate Manhattan distance (Grid distance)
        int gridDistance = Mathf.Abs(GridPosition.x - _targetPlayer.GridPosition.x) + 
                           Mathf.Abs(GridPosition.y - _targetPlayer.GridPosition.y);

        // If adjacent (distance 1), attack. Otherwise, chase.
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
    /// Detects the player using a LayerMask instead of tags for better performance.
    /// </summary>
    private void DetectPlayer()
    {
        // Using OverlapCircleAll to ensure we don't miss the player if multiple colliders overlap
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _detectionRadius, _playerLayer);
        
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out EntityPlayer player))
            {
                _targetPlayer = player;
                return;
            }
        }

        _targetPlayer = null; 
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
                    // If blocked, try alternative axis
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
            Debug.Log("Enemy attacks Player!");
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

    /// <summary>
    /// Draws a yellow wire sphere in the Scene view to visualize the detection radius.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}