using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillExecutor : MonoBehaviour
{
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private SkillTargetValidator validator;

    [Header("Projectile Prefab")]
    [SerializeField] private ProjectileView projectilePrefab;

    private void Awake()
    {
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerEntity == null && playerMovement != null) playerEntity = playerMovement.GetComponent<PlayerBaseEntity>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (validator == null) validator = FindFirstObjectByType<SkillTargetValidator>();
    }

    public bool TryExecuteSmallSword(SkillCardDataSO skillData, GridCoordinate targetCoord)
    {
        if (skillData == null) return false;

        if (playerEntity == null || playerMovement == null || validator == null)
        {
            Debug.LogError("<color=red>[SkillExecutor]</color> Dependensi belum siap!");
            return false;
        }

        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning($"<color=red>[SkillExecutor]</color> Mana tidak mencukupi!");
            return false;
        }

        if (!validator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, targetCoord, skillData, out EnemyBaseEntity enemy))
        {
            return false;
        }

        playerEntity.ConsumeMana(skillData.ManaCost);

        float damage = skillData.StatsData != null ? skillData.StatsData.GetStatValue("Damage", 10f) : 10f;
        Debug.Log($"<color=green>[SkillExecutor]</color> Small Sword BERHASIL! {damage} DMG ke {enemy.EntityData.EntityName}.");
        enemy.TakeDamage(damage);

        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, playerMovement.CurrentCoordinate);
        return true;
    }

    /// <summary>
    /// Mengeksekusi skill Dodge: memindahkan Player ke tile tujuan yang dihitung oleh DodgePathCalculator.
    /// </summary>
    public bool TryExecuteDodge(SkillCardDataSO skillData, GridCoordinate destination, List<GridCoordinate> validDestinations)
    {
        if (skillData == null || playerEntity == null || playerMovement == null || occupancyManager == null)
            return false;
        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning($"<color=red>[SkillExecutor]</color> Mana tidak mencukupi untuk Dodge! Butuh: {skillData.ManaCost}, Tersedia: {playerEntity.CurrentMana}");
            return false;
        }
        if (validDestinations == null || !validDestinations.Contains(destination))
        {
            Debug.LogWarning($"<color=yellow>[SkillExecutor]</color> Tujuan Dodge {destination} tidak valid!");
            return false;
        }

        playerEntity.ConsumeMana(skillData.ManaCost);

        GridCoordinate prevCoord = playerMovement.CurrentCoordinate;
        occupancyManager.MoveEntity(playerEntity, prevCoord, destination);
        playerMovement.TeleportTo(destination);
        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, destination);
        return true;
    }

    /// <summary>
    /// Mengeksekusi skill RegenMana pada Player.
    /// Membaca nilai pemulihan dari stat "Mana" pada StatsData.
    /// </summary>
    public bool TryExecuteRegenMana(SkillCardDataSO skillData)
    {
        if (skillData == null || playerEntity == null || playerMovement == null)
        {
            return false;
        }

        if (playerEntity.CurrentMana >= playerEntity.MaxMana)
        {
            Debug.LogWarning("<color=yellow>[SkillExecutor]</color> Mana sudah penuh! RegenMana tidak dapat digunakan.");
            return false;
        }
        int restoreAmount = 10;
        if (skillData.StatsData != null)
        {
            float val = skillData.StatsData.GetStatValue("Mana", -1f);
            if (val > 0f)
            {
                restoreAmount = Mathf.RoundToInt(val);
            }
            else
            {
                Debug.LogWarning($"[SkillExecutor] Stat 'Mana' tidak ditemukan pada {skillData.SkillName}. Default ke 10.");
            }
        }

        bool restored = playerEntity.RestoreMana(restoreAmount);
        if (!restored)
        {
            return false;
        }

        Debug.Log($"<color=green>[SkillExecutor]</color> RegenMana BERHASIL! Memulihkan +{restoreAmount} Mana. Sisa Mana: {playerEntity.CurrentMana}/{playerEntity.MaxMana}");
        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, playerMovement.CurrentCoordinate);
        return true;
    }

     /// <summary>
    /// Mengeksekusi LongRange: meluncurkan projectile, lalu memberikan damage setelah tiba.
    /// </summary>
    public bool TryExecuteLongRange(SkillCardDataSO skillData, GridCoordinate targetCoord, Action OnComplete)
    {
        if (skillData == null || playerEntity == null || playerMovement == null || validator == null || gridManager == null)
            return false;

        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning("<color=red>[SkillExecutor]</color> Mana tidak mencukupi untuk LongRange!");
            return false;
        }

        if (!validator.ValidateRangedAttackTarget(playerMovement.CurrentCoordinate, targetCoord, skillData, out EnemyBaseEntity enemy))
        return false;

        Vector3 startPos = gridManager.GetWorldPosition(playerMovement.CurrentCoordinate);
        Vector3 targetPos = gridManager.GetWorldPosition(targetCoord);

        ProjectileView projInstance;
        if (projectilePrefab != null)
        {
            projInstance = Instantiate(projectilePrefab, startPos, Quaternion.identity);
        }
        else
        {
            GameObject tempProj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tempProj.transform.localScale = Vector3.one * 0.35f;
            projInstance = tempProj.AddComponent<ProjectileView>();
        }

        projInstance.Launch(startPos, targetPos, () =>
        {
            if (enemy != null && !enemy.IsDead)
            {
                playerEntity.ConsumeMana(skillData.ManaCost);
                float damage = skillData.StatsData != null ? skillData.StatsData.GetStatValue("Damage", 15f) : 15f;
                Debug.Log($"<color=green>[SkillExecutor]</color> LongRange mengenai {enemy.EntityData.EntityName} sebesar {damage} DMG!");
                enemy.TakeDamage(damage);
                PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, playerMovement.CurrentCoordinate);
            }

            OnComplete?.Invoke();
        });

        return true;

    }
}