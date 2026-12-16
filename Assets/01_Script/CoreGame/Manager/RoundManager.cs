using System;
using UnityEngine;

public enum RoundState
{
    Preparing,
    PlayerTurn,
    Resolving,
    Finished
}

public class RoundManager : MonoBehaviour
{
    private const int GlassCount = 3;

    [SerializeField] private DrinkData[] _drinkPool;
    [SerializeField] private EntityPlayer _player;
    [SerializeField] private EntityEnemy _enemy;

    private readonly DrinkData[] _glasses = new DrinkData[GlassCount];
    private RoundState _state;

    public event Action TurnStarted;
    public event Action TurnResolved;
    public event Action<bool> RoundFinished;

    public int PlayerIntoxication => _player.Intoxication;
    public int EnemyIntoxication => _enemy.Intoxication;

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
    /// Fills the glasses with random drinks.
    /// </summary>
    private void StartTurn()
    {
        _state = RoundState.Preparing;

        for (int i = 0; i < GlassCount; i++)
        {
            _glasses[i] = _drinkPool[UnityEngine.Random.Range(0, _drinkPool.Length)];
        }

        _state = RoundState.PlayerTurn;
        TurnStarted?.Invoke();
    }

    /// <summary>
    /// Called by a UI button with glass index 0 to 2.
    /// </summary>
    public void ChooseGlass(int playerIndex)
    {
        if (_state != RoundState.PlayerTurn) return;
        _state = RoundState.Resolving;

        int enemyIndex = _enemy.ChooseGlass(playerIndex, GlassCount);

        _player.Drink(_glasses[playerIndex]);
        _enemy.Drink(_glasses[enemyIndex]);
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