using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TableView : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private GlassUI _glassPrefab;
    [SerializeField] private Transform _glassContainer;
    [SerializeField] private Button _lockInButton;
    [SerializeField] private Button _changeButton;
    [SerializeField] private TMP_Text _changeText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private StatusUI _playerStatus;
    [SerializeField] private StatusUI _enemyStatus;

    private readonly GlassUI[] _glasses = new GlassUI[ShotTable.GlassCount];

    /// <summary>
    /// Creates the glasses and connects round events. Called by GameManager.
    /// </summary>
    public void Initialize()
    {
        for (int i = 0; i < _glasses.Length; i++)
        {
            _glasses[i] = Instantiate(_glassPrefab, _glassContainer);
            _glasses[i].Initialize(i, _roundManager.ChooseGlass);
        }

        _lockInButton.onClick.AddListener(_roundManager.LockIn);
        _changeButton.onClick.AddListener(_roundManager.ChangeBottles);

        _roundManager.TurnStarted += ShowPreview;
        _roundManager.BottlesChanged += ShowPreview;
        _roundManager.SelectionStarted += ShowSelection;
        _roundManager.RoundFinished += ShowResult;
        _roundManager.TurnResolved += ShowDrinking;
        _roundManager.CardUsed += HandleCardUsed;
        _roundManager.TargetRequested += ShowTargetHint;
    }

    private void OnDestroy()
    {
        _roundManager.TurnStarted -= ShowPreview;
        _roundManager.BottlesChanged -= ShowPreview;
        _roundManager.SelectionStarted -= ShowSelection;
        _roundManager.RoundFinished -= ShowResult;
        _roundManager.TurnResolved -= ShowDrinking;
        _roundManager.CardUsed -= HandleCardUsed;
        _roundManager.TargetRequested -= ShowTargetHint;
    }

    /// <summary>
    /// Shows each bottle strength and refreshes the status.
    /// </summary>
    private void ShowPreview()
    {
        // Uses bottle order, so the shuffled glass positions stay secret
        for (int i = 0; i < _glasses.Length; i++)
        {
            _glasses[i].ShowStrength(_roundManager.Bottles[i].Strength);
        }

        _lockInButton.interactable = true;
        _changeButton.interactable = _roundManager.ChangesLeft > 0;
        _changeText.text = $"Change ({_roundManager.ChangesLeft})";
        _statusText.text = string.Empty;
        RefreshStatus();
    }

    /// <summary>
    /// Refreshes the status and any glass changed by a card.
    /// </summary>
    private void HandleCardUsed()
    {
        for (int i = 0; i < _glasses.Length; i++)
        {
            if (_roundManager.TryGetRevealedStrength(i, out int strength))
            {
                _glasses[i].Reveal(strength);
            }
            else
            {
                _glasses[i].HideStrength();
            }
        }

        _statusText.text = "Now pick a glass to drink";
        RefreshStatus();
    }

    /// <summary>
    /// Asks the player to pick a target glass.
    /// </summary>
    private void ShowTargetHint() => _statusText.text = "Pick a glass for your card";

    /// <summary>
    /// Locks the glasses while both sides are drinking.
    /// </summary>
    private void ShowDrinking()
    {
        foreach (GlassUI glass in _glasses)
        {
            glass.SetInteractable(false);
        }

        _statusText.text = "Drinking...";
        RefreshStatus();
    }

    /// <summary>
    /// Updates both status panels.
    /// </summary>
    private void RefreshStatus()
    {
        _playerStatus.Refresh(_roundManager.PlayerIntoxication, _roundManager.PlayerMaxIntoxication);
        _enemyStatus.Refresh(_roundManager.EnemyIntoxication, _roundManager.EnemyMaxIntoxication);
    }

    /// <summary>
    /// Hides all strengths so the player can pick.
    /// </summary>
    private void ShowSelection()
    {
        foreach (GlassUI glass in _glasses)
        {
            glass.HideStrength();
        }

        _lockInButton.interactable = false;
        _changeButton.interactable = false;
    }

    /// <summary>
    /// Locks all input and shows the winner.
    /// </summary>
    private void ShowResult(bool isPlayerWin)
    {
        foreach (GlassUI glass in _glasses)
        {
            glass.SetInteractable(false);
        }

        _lockInButton.interactable = false;
        _changeButton.interactable = false;
        RefreshStatus();
        _statusText.text = isPlayerWin ? "You win!" : "You lose!";
    }
}