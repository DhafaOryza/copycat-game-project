using System;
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

    /// <summary>
    /// Memvalidasi target berdasarkan arah cardinal dan nilai dinamis Range dari StatsData.
    /// </summary>
    public bool ValidateSmallSwordTarget(GridCoordinate playerCoord, GridCoordinate targetCoord, SkillCardDataSO skillData, out EnemyBaseEntity validEnemy)
    {
        validEnemy = null;

        if (gridManager == null || occupancyManager == null)
        {
            Debug.LogError("<color=red>[SkillTargetValidator]</color> GridManager atau OccupancyManager belum terhubung!");
            return false;
        }

        if (!gridManager.IsInsideGrid(targetCoord)) return false;

        // Ambil nilai Range dari StatsData
        int range = GetSkillRange(skillData);

        int dx = targetCoord.X - playerCoord.X;
        int dy = targetCoord.Y - playerCoord.Y;

        int absX = Mathf.Abs(dx);
        int absY = Mathf.Abs(dy);

        // 1. Harus berada di salah satu garis lurus cardinal (bukan petak sendiri dan bukan diagonal)
        bool isCardinal = (absX == 0 && absY > 0) || (absY == 0 && absX > 0);
        if (!isCardinal) return false;

        // 2. Jarak tidak boleh melebihi Range
        int distance = Mathf.Max(absX, absY);
        if (distance > range) return false;

        // 3. Harus terdapat Enemy yang masih hidup pada petak tersebut
        BaseEntity entityAtTarget = occupancyManager.GetEntityAt(targetCoord);
        if (entityAtTarget is EnemyBaseEntity enemy && !enemy.IsDead)
        {
            validEnemy = enemy;
            return true;
        }

        return false;
    }

    public bool ValidateRangedAttackTarget(GridCoordinate playerCoord, GridCoordinate targetCoord, SkillCardDataSO skilldata, out EnemyBaseEntity validEnemy)
    {
        validEnemy = null;
        if (gridManager == null || occupancyManager == null || !gridManager.IsInsideGrid(targetCoord)) return false;

        int range = GetSkillRange(skilldata);
        int dx = targetCoord.X - playerCoord.X;
        int dy = targetCoord.Y - playerCoord.Y;

        int absX = Mathf.Abs(dx);
        int absY = Mathf.Abs(dy);

        bool isCardinal = ((absX == 0 && absY > 0) || (absY == 0 && absX > 0));
        bool isDiagonal = (absX == absY && absX > 0);
        if (!isCardinal && !isDiagonal) return false;

        int distance = Mathf.Max(absX, absY);
        if (distance > range) return false;

        int stepX = Math.Sign(dx);
        int stepY = Math.Sign(dy);

        for (int s = 1; s < distance; s++)
        {
            GridCoordinate pathTile = new GridCoordinate(playerCoord.X + stepX * s, playerCoord.Y + stepY * s);
            if (occupancyManager.IsTileOccupied(pathTile))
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

    public int GetSkillRange(SkillCardDataSO skillData)
    {
        if (skillData == null || skillData.StatsData == null)
        {
            Debug.LogWarning("[SkillTargetValidator] StatsData tidak ditemukan! Menggunakan default Range 1.");
            return 1;
        }

        float rangeVal = skillData.StatsData.GetStatValue("Range", -1f);
        if (rangeVal <= 0f)
        {
            Debug.LogWarning($"[SkillTargetValidator] Stat 'Range' tidak ditemukan pada {skillData.SkillName}! Menggunakan default Range 1.");
            return 1;
        }

        return Mathf.RoundToInt(rangeVal);
    }
}