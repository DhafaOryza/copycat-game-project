using UnityEngine;

/// <summary>
/// The computer opponent.
/// </summary>
public class EntityEnemy : EntityBase
{
    // Enemy loses as soon as the limit is reached
    public override bool IsDefeated => Intoxication >= MaxIntoxication;

    /// <summary>
    /// Picks one of the glasses the player did not take.
    /// </summary>
    public int ChooseGlass(int playerIndex, int glassCount)
    {
        int offset = Random.Range(1, glassCount);
        return (playerIndex + offset) % glassCount;
    }
}