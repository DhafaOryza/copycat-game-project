using UnityEngine;

[CreateAssetMenu(menuName = "Game/Cards/Sober Up")]
public class SoberUpCard : CardData
{
    [SerializeField] private int _recoverAmount = 3;

    /// <summary>
    /// Lowers the player intoxication.
    /// </summary>
    public override void Use(ShotTable table, EntityPlayer player, int glassIndex)
    {
        player.Recover(_recoverAmount);
    }
}