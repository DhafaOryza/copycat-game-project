using System.Collections.Generic;
using UnityEngine;

public enum EnemyAction
{
    None,
    Wander,
    Move,
    Turn,
    Attack
}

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

    // 8 arah pergerakan grid (King's movement)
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
    /// Mengevaluasi kondisi dan mengeksekusi TEPAT SATU aksi per giliran:
    /// - Attack: jika adjacent dan menghadap Player.
    /// - Turn: jika adjacent tetapi belum menghadap Player.
    /// - Move: jika Player dalam vision tetapi belum adjacent.
    /// - Wander: jika Player di luar vision.
    /// </summary>
    public void TakeTurn(GridCoordinate playerCoordinate, PlayerBaseEntity playerTarget)
    {
        // 1. Validasi kondisi hidup musuh
        if (enemyEntity == null || enemyEntity.IsDead) return;

        // 2. Validasi kondisi hidup Player
        if (playerTarget != null && playerTarget.IsDead) return;

        // 3. Evaluasi Vision
        bool playerInVision = IsInVision(playerCoordinate);

        if (!playerInVision)
        {
            enemyEntity.SetState(EnemyBaseEntity.EnemyState.Wandering);
            ExecuteWandering();
            return;
        }

        enemyEntity.SetState(EnemyBaseEntity.EnemyState.Chasing);

        int dx = playerCoordinate.X - CurrentCoordinate.X;
        int dy = playerCoordinate.Y - CurrentCoordinate.Y;
        int chebyshevDist = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));

        // Syarat Jarak Serang: 1 petak (Chebyshev == 1)
        bool isAdjacent = (chebyshevDist == 1);

        if (isAdjacent)
        {
            // Periksa apakah arah hadap sudah sesuai
            if (IsFacingTarget(dx, dy))
            {
                // AKSI: ATTACK (Menghabiskan seluruh aksi turn ini)
                ExecuteAttack(playerTarget);
                return;
            }
            else
            {
                // AKSI: TURN (Hanya memutar visualRoot, tidak bergerak atau menyerang)
                ExecuteTurn(dx, dy);
                return;
            }
        }

        // AKSI: MOVE (Mendekati Player jika belum dalam jarak serang)
        ExecuteChasing(playerCoordinate);
    }

    public bool IsInVision(GridCoordinate target)
    {
        if (enemyEntity.EnemyData == null) return false;

        int range = enemyEntity.EnemyData.VisionRange;
        int dx = Mathf.Abs(target.X - CurrentCoordinate.X);
        int dy = Mathf.Abs(target.Y - CurrentCoordinate.Y);

        return dx <= range && dy <= range && (dx > 0 || dy > 0);
    }

    private bool IsFacingTarget(int dx, int dy)
    {
        if (visualFacing == null) return true;

        EntityVisualFacing.Direction idealFacing = visualFacing.GetDirectionToTarget(dx, dy);
        return visualFacing.CurrentFacing == idealFacing;
    }

    private void ExecuteAttack(PlayerBaseEntity target)
    {
        if (target == null || target.IsDead) return;

        float damage = enemyEntity.EnemyData != null ? enemyEntity.EnemyData.AttackDamage : 10f;

        Debug.Log($"<color=orange>[EnemyAttack]</color> {enemyEntity.EntityData.EntityName} menyerang {target.EntityData.EntityName} sebesar {damage} DMG!", this);

        // Berikan damage melalui sistem BaseEntity
        target.TakeDamage(damage);
    }

    private void ExecuteTurn(int dx, int dy)
    {
        if (visualFacing == null) return;

        EntityVisualFacing.Direction newFacing = visualFacing.GetDirectionToTarget(dx, dy);
        visualFacing.SetFacing(newFacing);

        // Debug.Log($"<color=yellow>[EnemyTurn]</color> {enemyEntity.EntityData.EntityName} memilih TURN menghadap {newFacing}.", this);
    }

    private void ExecuteChasing(GridCoordinate target)
    {
        GridCoordinate nextStep = FindNextStepBFS(target);

        if (gridManager.IsInsideGrid(nextStep) && !occupancyManager.IsTileOccupied(nextStep))
        {
            // Debug.Log($"<color=cyan>[EnemyMove]</color> {enemyEntity.EntityData.EntityName} memilih MOVE ke {nextStep}.", this);
            MoveTo(nextStep);
        }
        else
        {
            // Debug.Log($"[EnemyTurn] {enemyEntity.EntityData.EntityName} terhalang dan tidak dapat melangkah.", this);
        }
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
            // Debug.Log($"[EnemyWander] {enemyEntity.EntityData.EntityName} memilih WANDER ke {chosen}.", this);
            MoveTo(chosen);
        }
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

                bool isTarget = (next == target);
                if (occupancyManager.IsTileOccupied(next) && !isTarget) continue;

                cameFrom[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!found) return CurrentCoordinate;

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