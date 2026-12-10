using UnityEngine;

public class SkillExecutor : MonoBehaviour
{
    [SerializeField] private PlayerBaseEntity playerEntity;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private SkillTargetValidator validator;

    private void Awake()
    {
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerEntity == null && playerMovement != null) playerEntity = playerMovement.GetComponent<PlayerBaseEntity>();
        if (validator == null) validator = FindFirstObjectByType<SkillTargetValidator>();
    }

    public bool TryExecuteSmallSword(SkillCardDataSO skillData, GridCoordinate targetCoord)
    {
        if (skillData == null)
        {
            Debug.LogWarning("<color=red>[SkillExecutor]</color> SkillCardDataSO bernilai null!");
            return false;
        }

        if (playerEntity == null || playerMovement == null || validator == null)
        {
            Debug.LogError("<color=red>[SkillExecutor]</color> Dependensi PlayerEntity / Movement / Validator belum siap!");
            return false;
        }

        // 1. Cek kecukupan Mana
        if (!playerEntity.HasEnoughMana(skillData.ManaCost))
        {
            Debug.LogWarning($"<color=red>[SkillExecutor]</color> Mana tidak mencukupi! Butuh: {skillData.ManaCost}, Tersedia: {playerEntity.CurrentMana}");
            return false;
        }

        // 2. Validasi Target dengan Range Dinamis
        if (!validator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, targetCoord, skillData, out EnemyBaseEntity enemy))
        {
            Debug.LogWarning($"<color=yellow>[SkillExecutor]</color> Target di {targetCoord} tidak valid untuk Small Sword (di luar Range atau bukan Enemy cardinal).");
            return false;
        }

        // 3. Konsumsi Mana
        playerEntity.ConsumeMana(skillData.ManaCost);

        // 4. Hitung & Berikan Damage
        float damage = skillData.StatsData != null ? skillData.StatsData.GetStatValue("Damage", 10f) : 10f;
        Debug.Log($"<color=green>[SkillExecutor]</color> Eksekusi Small Sword BERHASIL! {damage} DMG diberikan ke {enemy.EntityData.EntityName}. Sisa HP Enemy: {enemy.CurrentHealth - damage}");
        
        enemy.TakeDamage(damage);

        // 5. Commit Player Action
        PlayerActionSystem.CommitAction(PlayerActionType.Skill, skillData.TriggerTurn, playerMovement.CurrentCoordinate);
        return true;
    }
}