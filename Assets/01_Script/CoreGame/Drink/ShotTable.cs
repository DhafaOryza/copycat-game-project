using System.Collections.Generic;
using UnityEngine;

public class ShotTable
{
    public const int GlassCount = 3;

    private readonly DrinkData[] _bottles = new DrinkData[GlassCount];
    private readonly DrinkData[] _glasses = new DrinkData[GlassCount];

    private readonly bool[] _isRevealed = new bool[GlassCount];

    public IReadOnlyList<DrinkData> Bottles => _bottles;

    /// <summary>
    /// Picks the bottles, pours them, then shuffles the glasses.
    /// </summary>
    public void Prepare(DrinkPool pool)
    {
        for (int i = 0; i < GlassCount; i++)
        {
            _bottles[i] = pool.GetRandomDrink();
            _glasses[i] = _bottles[i];
            _isRevealed[i] = false;
        }

        Shuffle();
    }

    /// <summary>
    /// Returns the drink inside a specific glass.
    /// </summary>
    public DrinkData GetDrink(int glassIndex) => _glasses[glassIndex];

    /// <summary>
    /// Replaces the drink inside a specific glass.
    /// </summary>
    public void SetDrink(int glassIndex, DrinkData drink)
    {
        _glasses[glassIndex] = drink;
        _isRevealed[glassIndex] = false; // Old information is no longer valid
    }

    /// <summary>
    /// Marks a glass as seen by the player.
    /// </summary>
    public void Reveal(int glassIndex) => _isRevealed[glassIndex] = true;

    /// <summary>
    /// Returns true if the player has seen this glass.
    /// </summary>
    public bool IsRevealed(int glassIndex) => _isRevealed[glassIndex];

    /// <summary>
    /// Randomizes the glass positions (Fisher-Yates).
    /// </summary>
    private void Shuffle()
    {
        for (int i = _glasses.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            DrinkData temp = _glasses[i];
            _glasses[i] = _glasses[randomIndex];
            _glasses[randomIndex] = temp;
        }
    }
}