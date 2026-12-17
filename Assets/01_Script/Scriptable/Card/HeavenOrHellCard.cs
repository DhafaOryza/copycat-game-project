using UnityEngine;

[CreateAssetMenu(menuName = "Game/Cards/Heaven Or Hell")]
public class HeavenOrHellCard : CardData
{
    [SerializeField] private DrinkData _heavenDrink;
    [SerializeField] private DrinkData _hellDrink;

    public override bool NeedsTarget => true;

    /// <summary>
    /// Turns the chosen glass into the heaven or hell drink.
    /// </summary>
    public override void Use(ShotTable table, EntityPlayer player, int glassIndex)
    {
        bool isHeaven = Random.value < 0.5f;

        table.SetDrink(glassIndex, isHeaven ? _heavenDrink : _hellDrink);
    }
}