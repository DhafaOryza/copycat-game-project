using UnityEngine;

/// <summary>
/// Data for a single drink type.
/// </summary>
[CreateAssetMenu(menuName = "Game/Drink Data")]
public class DrinkData : ScriptableObject
{
    [SerializeField] private string _drinkName;
    [SerializeField] private int _strength;

    public string DrinkName => _drinkName;
    public int Strength => _strength;
}