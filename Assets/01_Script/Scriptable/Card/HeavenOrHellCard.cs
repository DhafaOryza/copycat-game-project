using UnityEngine;

[CreateAssetMenu(menuName = "Game/Cards/Heaven Or Hell")]
public class HeavenOrHellCard : CardData
{
    [SerializeField] private DrinkData _heavenDrink;
    [SerializeField] private DrinkData _hellDrink;

    /// <summary>
    /// Turns one random glass into the heaven or hell drink.
    /// </summary>
    public override void Use(ShotTable table, EntityPlayer player)
    {
        int glassIndex = Random.Range(0, ShotTable.GlassCount);
        bool isHeaven = Random.value < 0.5f;

        table.SetDrink(glassIndex, isHeaven ? _heavenDrink : _hellDrink);
    }
}