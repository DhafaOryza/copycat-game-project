using System.Collections.Generic;
using UnityEngine;

public class EnemyAIController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private EnemyBaseEntity enemyEntity;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private EntityVisualFacing visualFacing;

    [Header("Position")]
    [SerializeField] private GridCoordinate startingCoordinate;

    public GridCoordinate CurrentCoordinate { get; private set; }

    // 8 arah pergerakan (King's move)
    private static readonly (int dx, int dy)[] Directions =
    {
        (1, 0), (-1, 0), (0, 1), (0, -1),
        (1, 1), (1, -1), (-1, 1), (-1, -1)
    };

    private void Awake()
    {
        if (enemyEntity == null) enemyEntity = GetComponent<EnemyBaseEntity>();
        if (visualFacing == null) visualFacing = GetComponent<EntityVisualFacing>();
    }

    private void Start()
    {
        if (gridManager == null || occupancyManager == null || enemyEntity == null)
        {
            Debug.LogError($"{name}: Dependensi EnemyAIController belum lengkap!", this);
            return;
        }

        CurrentCoordinate = startingCoordinate;
        if (!gridManager.IsInsideGrid(CurrentCoordinate))
        {
            CurrentCoordinate = new GridCoordinate(0, 0);
        }

        transform.position = gridManager.GetWorldPosition(CurrentCoordinate);
        occupancyManager.Register(enemyEntity, CurrentCoordinate);

        enemyEntity.OnEntityDied += HandleEntityDied;
    }

    private void OnDestroy()
    {
        if (enemyEntity != null)
        {
            enemyEntity.OnEntityDied -= HandleEntityDied;
        }

        if (occupancyManager != null)
        {
            occupancyManager.Unregister(CurrentCoordinate);
        }
    }

    private void HandleEntityDied(BaseEntity entity)
    {
        if (occupancyManager != null)
        {
            occupancyManager.Unregister(CurrentCoordinate);
        }
    }

    /// <summary>
    /// Dipanggil per giliran untuk mengeksekusi logika AI.
    /// </summary>
    public void TakeTurn(GridCoordinate playerCoordinate)
    {
        if (enemyEntity == null || enemyEntity.IsDead) return;

        bool playerInVision = IsInVision(playerCoordinate);

        if (playerInVision)
        {
            enemyEntity.SetState(EnemyBaseEntity.EnemyState.Chasing);
            ExecuteChasing(playerCoordinate);
        }
        else
        {
            enemyEntity.SetState(EnemyBaseEntity.EnemyState.Wandering);
            ExecuteWandering();
        }
    }

    public bool IsInVision(GridCoordinate target)
    {
        if (enemyEntity.EnemyData == null) return false;

        int range = enemyEntity.EnemyData.VisionRange;
        int dx = Mathf.Abs(target.X - CurrentCoordinate.X);
        int dy = Mathf.Abs(target.Y - CurrentCoordinate.Y);

        // Vision kotak (2 * range + 1)
        return dx <= range && dy <= range && (dx > 0 || dy > 0);
    }

    private void ExecuteWandering()
    {
        List<GridCoordinate> validMoves = new List<GridCoordinate>();

        foreach (var dir in Directions)
        {
            GridCoordinate target = new GridCoordinate(CurrentCoordinate.X + dir.dx, CurrentCoordinate.Y + dir.dy);

            if (gridManager.IsInsideGrid(target) && !occupancyManager.IsTileOccupied(target))
            {
                validMoves.Add(target);
            }
        }

        if (validMoves.Count > 0)
        {
            GridCoordinate chosen = validMoves[Random.Range(0, validMoves.Count)];
            MoveTo(chosen);
        }
    }

    private void ExecuteChasing(GridCoordinate target)
    {
        GridCoordinate nextStep = FindNextStepBFS(target);
        if (gridManager.IsInsideGrid(nextStep) && !occupancyManager.IsTileOccupied(nextStep))
            MoveTo(nextStep);
    }

    private GridCoordinate FindNextStepBFS(GridCoordinate target)
    {
        Queue<GridCoordinate> queue = new Queue<GridCoordinate>();
        Dictionary<GridCoordinate, GridCoordinate> cameFrom = new Dictionary<GridCoordinate, GridCoordinate>();

        queue.Enqueue(CurrentCoordinate);
        cameFrom[CurrentCoordinate] = CurrentCoordinate;

        bool found = false;

        while (queue.Count > 0)
        {
            GridCoordinate current = queue.Dequeue();

            if (current == target)
            {
                found = true;
                break;
            }

            foreach (var dir in Directions)
            {
                GridCoordinate next = new GridCoordinate(current.X + dir.dx, current.Y + dir.dy);

                if (!gridManager.IsInsideGrid(next)) continue;
                if (cameFrom.ContainsKey(next)) continue;

                // Petak target (Player) diperbolehkan dilewati dalam pencarian jalur,
                // namun rintangan lain tidak boleh dilewati
                bool isTarget = (next == target);
                if (occupancyManager.IsTileOccupied(next) && !isTarget) continue;

                cameFrom[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!found) return CurrentCoordinate;

        // Rekonstruksi jalur dari target kembali ke CurrentCoordinate untuk menemukan 1 langkah pertama
        GridCoordinate curr = target;
        while (cameFrom[curr] != CurrentCoordinate)
        {
            curr = cameFrom[curr];
        }

        return curr;
    }

    private void MoveTo(GridCoordinate destination)
    {
        Vector2 moveDirection = new Vector2(destination.X - CurrentCoordinate.X, destination.Y - CurrentCoordinate.Y);

        occupancyManager.MoveEntity(enemyEntity, CurrentCoordinate, destination);
        CurrentCoordinate = destination;
        transform.position = gridManager.GetWorldPosition(CurrentCoordinate);

        if (visualFacing != null)
        {
            visualFacing.SetFacingFromMovement(moveDirection);
        }
    }
}