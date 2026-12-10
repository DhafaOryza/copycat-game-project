using UnityEngine;

public class SkillTargetValidator : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;

    /// <summary>
    /// Memvalidasi apakah target memenuhi aturan Small Sword:
    /// - Harus berada di dalam grid.
    /// - Harus ada EnemyBaseEntity yang masih hidup.
    /// - Tepat 1 tile dalam 4 arah cardinal (Atas, Bawah, Kiri, Kanan). Diagonal dilarang.
    /// </summary>
    public bool ValidateSmallSwordTarget(GridCoordinate playerCoord, GridCoordinate targetCoord, out EnemyBaseEntity validEnemy)
    {
        validEnemy = null;

        if (!gridManager.IsInsideGrid(targetCoord)) return false;

        int dx = targetCoord.X - playerCoord.X;
        int dy = targetCoord.Y - playerCoord.Y;

        int absX = Mathf.Abs(dx);
        int absY = Mathf.Abs(dy);

        // Hanya 4 arah cardinal dengan range tepat 1: (1,0), (-1,0), (0,1), (0,-1)
        bool isCardinalAdjacent = (absX + absY == 1);
        if (!isCardinalAdjacent) return false;

        BaseEntity entityAtTarget = occupancyManager.GetEntityAt(targetCoord);
        if (entityAtTarget is EnemyBaseEntity enemy && !enemy.IsDead)
        {
            validEnemy = enemy;
            return true;
        }

        return false;
    }
}