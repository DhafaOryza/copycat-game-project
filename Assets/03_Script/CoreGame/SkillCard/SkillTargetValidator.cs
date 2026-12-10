using UnityEngine;

public class SkillTargetValidator : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
    }

    public bool ValidateSmallSwordTarget(GridCoordinate playerCoord, GridCoordinate targetCoord, out EnemyBaseEntity validEnemy)
    {
        validEnemy = null;

        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError("<color=red>[SkillTargetValidator]</color> GridManager atau OccupancyManager belum terhubung!");
            return false;
        }

        if (!gridManager.IsInsideGrid(targetCoord)) return false;

        int dx = targetCoord.X - playerCoord.X;
        int dy = targetCoord.Y - playerCoord.Y;

        int absX = Mathf.Abs(dx);
        int absY = Mathf.Abs(dy);

        // Hanya 4 arah cardinal (Atas, Bawah, Kiri, Kanan) jarak tepat 1
        bool isCardinalAdjacent = (absX + absY == 1);
        if (!isCardinalAdjacent)
        {
            return false;
        }

        BaseEntity entityAtTarget = occupancyManager.GetEntityAt(targetCoord);
        if (entityAtTarget is EnemyBaseEntity enemy && !enemy.IsDead)
        {
            validEnemy = enemy;
            return true;
        }

        return false;
    }
}