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
            Debug.LogError($"{name}: Entity Data bukan bertipe PlayerEntityDataSO!", this);
            enabled = false;
            return;
        }

        maxMana = PlayerData.MaxMana;
        currentMana = maxMana;

        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    public bool HasEnoughMana(int amount)
    {
        return currentMana >= amount;
    }

    public bool ConsumeMana(int amount)
    {
        if (!HasEnoughMana(amount)) return false;

        currentMana -= amount;
        OnManaChanged?.Invoke(currentMana, maxMana);
        return true;
    }
}