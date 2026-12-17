using System;
using System.Collections;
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

    [SerializeField] private CardData[] _startingCards;
    [SerializeField] private float _drinkDuration = 1.5f;

    private readonly List<CardData> _hand = new List<CardData>();
    private readonly ShotTable _table = new ShotTable();

    private RoundState _state;
    private int _changesLeft;
    private CardData _pendingCard;

    public event Action TurnStarted;
    public event Action SelectionStarted;
    public event Action BottlesChanged;
    public event Action HandChanged;
    public event Action CardUsed;
    public event Action TargetRequested;
    public event Action TurnResolved;
    public event Action<bool> RoundFinished;

    public IReadOnlyList<DrinkData> Bottles => _table.Bottles;
    public IReadOnlyList<CardData> Hand => _hand;
    public bool CanUseCard => _state == RoundState.PlayerTurn;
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

        _hand.Clear();
        _hand.AddRange(_startingCards);
        HandChanged?.Invoke();

        StartTurn();
    }

    /// <summary>
    /// Prepares the table and shows the preview.
    /// </summary>
    private void StartTurn()
    {
        _state = RoundState.Preparing;
        _pendingCard = null;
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
    /// Uses a card once, then removes it from the hand.
    /// </summary>
    public void UseCard(CardData card)
    {
        if (!CanUseCard || !_hand.Contains(card)) return;

        if (card.NeedsTarget)
        {
            _pendingCard = card;
            TargetRequested?.Invoke();
            return;
        }

        _pendingCard = null;
        ResolveCard(card, -1); // -1 means the card has no target
    }

    /// <summary>
    /// Returns the strength of a glass only if it has been revealed.
    /// </summary>
    public bool TryGetRevealedStrength(int glassIndex, out int strength)
    {
        bool isRevealed = _table.IsRevealed(glassIndex);
        strength = isRevealed ? _table.GetDrink(glassIndex).Strength : 0;
        return isRevealed;
    }

    /// <summary>
    /// Applies the card and removes it from the hand.
    /// </summary>
    private void ResolveCard(CardData card, int glassIndex)
    {
        _hand.Remove(card);
        card.Use(_table, _player, glassIndex);
        HandChanged?.Invoke();
        CardUsed?.Invoke();
    }

    /// <summary>
    /// Called by a UI button with glass index 0 to 2.
    /// </summary>
    public void ChooseGlass(int playerIndex)
    {
        if (_state != RoundState.PlayerTurn) return;

        // A pending card uses this click as its target instead of drinking
        if (_pendingCard != null)
        {
            CardData card = _pendingCard;
            _pendingCard = null;
            ResolveCard(card, playerIndex);
            return;
        }

        _state = RoundState.Resolving;

        int enemyIndex = _enemy.ChooseGlass(playerIndex, ShotTable.GlassCount);

        _player.Drink(_table.GetDrink(playerIndex));
        _enemy.Drink(_table.GetDrink(enemyIndex));
        TurnResolved?.Invoke();

        StartCoroutine(CheckResultAfterDrink());
    }

    /// <summary>
    /// Waits for the drinking moment before checking the result.
    /// </summary>
    private IEnumerator CheckResultAfterDrink()
    {
        yield return new WaitForSeconds(_drinkDuration);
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