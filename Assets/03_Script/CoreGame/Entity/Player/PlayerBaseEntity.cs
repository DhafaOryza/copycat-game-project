using System;
using MCPForUnity.Editor.Tools.Animation;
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

    public bool RestoreMana(int amount)
    {
        if (amount <= 0 || currentMana >= MaxMana) return false;

        currentMana = Mathf.Min(currentMana + amount, maxMana);
        OnManaChanged?.Invoke(currentMana, maxMana);
        return true;
    }

    public void RestoreFullMana()
    {
        if (IsDead) return;
        
        currentMana = maxMana;
        OnManaChanged?.Invoke(currentMana, maxMana);
    }
}