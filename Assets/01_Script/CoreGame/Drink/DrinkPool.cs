using UnityEngine;

[CreateAssetMenu(menuName = "Game/Drink Pool")]
public class DrinkPool : ScriptableObject
{
    [SerializeField] private DrinkData[] _drinks;

    /// <summary>
    /// Returns a random drink from the pool.
    /// </summary>
    public DrinkData GetRandomDrink()
    {
        return _drinks[Random.Range(0, _drinks.Length)];
    }
}