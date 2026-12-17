using UnityEngine;

/// <summary>
/// Shared data and behaviour for everyone at the table.
/// </summary>
public abstract class EntityBase : MonoBehaviour
{
    [SerializeField] private int _maxIntoxication = 10;

    private int _intoxication;

    public int Intoxication => _intoxication;
    public int MaxIntoxication => _maxIntoxication;
    public abstract bool IsDefeated { get; }

    /// <summary>
    /// Applies the effect of a drink.
    /// </summary>
    public void Drink(DrinkData drink)
    {
        _intoxication = Mathf.Max(0, _intoxication + drink.Strength);
    }

    /// <summary>
    /// Lowers intoxication without going below zero.
    /// </summary>
    public void Recover(int amount)
    {
        _intoxication = Mathf.Max(0, _intoxication - amount);
    }

    /// <summary>
    /// Clears intoxication before a new round.
    /// </summary>
    public void ResetIntoxication()
    {
        _intoxication = 0;
    }
}