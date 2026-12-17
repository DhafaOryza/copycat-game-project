using UnityEngine;

[CreateAssetMenu(menuName = "Game/Cards/Check")]
public class CheckCard : CardData
{
    public override bool NeedsTarget => true;

    /// <summary>
    /// Reveals the strength of the chosen glass.
    /// </summary>
    public override void Use(ShotTable table, EntityPlayer player, int glassIndex)
    {
        table.Reveal(glassIndex);
    }
}