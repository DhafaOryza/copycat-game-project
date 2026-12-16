using UnityEngine;

/// <summary>
/// Tracks the intoxication of one participant.
/// </summary>
public class Participant
{
    private int _intoxication;
    private readonly int _maxIntoxication;

    public int Intoxication => _intoxication;
    public int MaxIntoxication => _maxIntoxication;

    public Participant(int maxIntoxication)
    {
        _maxIntoxication = maxIntoxication;
    }

    /// <summary>
    /// Applies the effect of a drink.
    /// </summary>
    public void Drink(DrinkData drink)
    {
        _intoxication = Mathf.Max(0, _intoxication + drink.Strength);
    }
}