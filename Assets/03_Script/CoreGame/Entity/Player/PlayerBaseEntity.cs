using System;
using UnityEngine;

public class PlayerBaseEntity : BaseEntity
{
    private int currentMana;
    private int maxMana;

    public int CurrentMana => currentMana;
    public int MaxMana => maxMana;

    public PlayerEntityDataSO PlayerData => EntityData as PlayerEntityDataSO;
    public event Action<int, int> OnManaChanged;

    protected override void Initialize()
    {
        base.Initialize();
        if (!enabled) return;

        if (PlayerData == null)
        {
            Debug.LogError(
                $"{name}: Entity Data yang dipasang bukan bertipe PlayerEntityDataSO!",
                this
            );
            enabled = false;
            return;
        }

        maxMana = PlayerData.MaxMana;
        currentMana = maxMana;

        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    /// <summary>
    /// Placeholder untuk eksekusi skill.
    /// Nantinya akan menerima parameter SkillSO dan membaca biaya mana dari skill tersebut.
    /// </summary>
    public virtual bool TryUseSkill()
    {
        return false;
    }
}