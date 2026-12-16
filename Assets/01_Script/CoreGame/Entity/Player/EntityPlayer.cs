/// <summary>
/// The human player.
/// </summary>
public class EntityPlayer : EntityBase
{
    // Player only loses when going OVER the limit
    public override bool IsDefeated => Intoxication > MaxIntoxication;
}