using System;
using System.Collections.Generic;
using UnityEngine;

public enum RoundState
{
    Preparing,
    Previewing,
    PlayerTurn,
    Resolving,
    Finished
}

public class RoundManager : MonoBehaviour
{
    [SerializeField] private EntityPlayer _player;
    [SerializeField] private EntityEnemy _enemy;
    [SerializeField] private DrinkPool _drinkPool;

    [SerializeField] private int _maxChangesPerTurn = 2;

    private readonly ShotTable _table = new ShotTable();

    private RoundState _state;
    private int _changesLeft;

    public event Action TurnStarted;
    public event Action SelectionStarted;
    public event Action BottlesChanged;
    public event Action TurnResolved;
    public event Action<bool> RoundFinished;

    public IReadOnlyList<DrinkData> Bottles => _table.Bottles;
    public int ChangesLeft => _changesLeft;
    public int PlayerIntoxication => _player.Intoxication;
    public int EnemyIntoxication => _enemy.Intoxication;
    public int PlayerMaxIntoxication => _player.MaxIntoxication;
    public int EnemyMaxIntoxication => _enemy.MaxIntoxication;

    /// <summary>
    /// Resets both entities and starts a new round. Called by GameManager.
    /// </summary>
    public void Initialize()
    {
        _player.ResetIntoxication();
        _enemy.ResetIntoxication();
        StartTurn();
    }

    /// <summary>
    /// Prepares the table and shows the preview.
    /// </summary>
    private void StartTurn()
    {
        _state = RoundState.Preparing;
        _table.Prepare(_drinkPool);
        _changesLeft = _maxChangesPerTurn;

        _state = RoundState.Previewing;
        TurnStarted?.Invoke();
    }

    /// <summary>
    /// Rerolls all three drinks. Called by the Change button.
    /// </summary>
    public void ChangeBottles()
    {
        if (_state != RoundState.Previewing || _changesLeft <= 0) return;

        _changesLeft--;
        _table.Prepare(_drinkPool);
        BottlesChanged?.Invoke();
    }

    /// <summary>
    /// Ends the preview so the player can pick a glass. Called by the Lock In button.
    /// </summary>
    public void LockIn()
    {
        if (_state != RoundState.Previewing) return;

        _state = RoundState.PlayerTurn;
        SelectionStarted?.Invoke();
    }

    /// <summary>
    /// Called by a UI button with glass index 0 to 2.
    /// </summary>
    public void ChooseGlass(int playerIndex)
    {
        if (_state != RoundState.PlayerTurn) return;
        _state = RoundState.Resolving;

        int enemyIndex = _enemy.ChooseGlass(playerIndex, ShotTable.GlassCount);

        _player.Drink(_table.GetDrink(playerIndex));
        _enemy.Drink(_table.GetDrink(enemyIndex));
        TurnResolved?.Invoke();

        CheckResult();
    }

    /// <summary>
    /// Ends the round or continues to the next turn.
    /// </summary>
    private void CheckResult()
    {
        // Player defeat is checked first, so a double knockout counts as a loss
        if (_player.IsDefeated)
        {
            FinishRound(false);
        }
        else if (_enemy.IsDefeated)
        {
            FinishRound(true);
        }
        else
        {
            StartTurn();
        }
    }

    /// <summary>
    /// Locks input and reports the winner.
    /// </summary>
    private void FinishRound(bool isPlayerWin)
    {
        _state = RoundState.Finished;
        RoundFinished?.Invoke(isPlayerWin);
    }
}