using System.Collections.Generic;
using UnityEngine;

public class SkillExecutor : MonoBehaviour
{
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private SkillTargetValidator validator;

    private void Awake()
    {
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerEntity == null && playerMovement != null) playerEntity = playerMovement.GetComponent<PlayerBaseEntity>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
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

        // 1. Cek Mana
        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning($"<color=red>[SkillExecutor]</color> Mana tidak mencukupi untuk Dodge! Butuh: {skillData.ManaCost}, Tersedia: {playerEntity.CurrentMana}");
            return false;
        }

        // 2. Validasi tujuan masuk ke dalam daftar kalkulasi
        if (validDestinations == null || !validDestinations.Contains(destination))
        {
            Debug.LogWarning($"<color=yellow>[SkillExecutor]</color> Tujuan Dodge {destination} tidak valid!");
            return false;
        }

        // 3. Konsumsi Mana
        playerEntity.ConsumeMana(skillData.ManaCost);

        // 4. Pindahkan Occupancy dan Posisi Player
        GridCoordinate prevCoord = playerMovement.CurrentCoordinate;
        occupancyManager.MoveEntity(playerEntity, prevCoord, destination);
        playerMovement.TeleportTo(destination);

        Debug.Log($"<color=green>[SkillExecutor]</color> Dodge BERHASIL! Dari {prevCoord} ke {destination}.");

        // 5. Commit Action (Hormati konfigurasi TriggerTurn)
        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, destination);
        return true;
    }
}