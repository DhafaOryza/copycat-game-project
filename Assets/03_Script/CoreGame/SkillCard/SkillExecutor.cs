using UnityEngine;

public class SkillExecutor : MonoBehaviour
{
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private SkillTargetValidator validator;

    public bool TryExecuteSmallSword(SkillCardDataSO skillData, GridCoordinate targetCoord)
    {
        if (skillData == null || playerEntity == null || playerMovement == null || validator == null)
            return false;

        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning("<color=red>[SkillExecutor]</color> Mana tidak cukup!");
            return false;
        }

        if (!validator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, targetCoord, out EnemyBaseEntity enemy))
        {
            return false;
        }

        playerEntity.ConsumeMana(skillData.ManaCost);

        float damage = skillData.StatsData != null ? skillData.StatsData.GetStatValue("Damage", 10f) : 10f;
        Debug.Log($"<color=green>[SkillExecutor]</color> Small Sword berhasil! Memberikan {damage} DMG ke {enemy.EntityData.EntityName}.");
        enemy.TakeDamage(damage);

        // Commit Player Action
        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, playerMovement.CurrentCoordinate);
        return true;
    }
}