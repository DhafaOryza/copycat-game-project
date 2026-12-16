using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TableView : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private GlassUI _glassPrefab;
    [SerializeField] private Transform _glassContainer;
    [SerializeField] private Button _lockInButton;
    [SerializeField] private TMP_Text _statusText;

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

        _roundManager.TurnStarted += ShowPreview;
        _roundManager.SelectionStarted += ShowSelection;
        _roundManager.RoundFinished += ShowResult;
    }

    private void OnDestroy()
    {
        _roundManager.TurnStarted -= ShowPreview;
        _roundManager.SelectionStarted -= ShowSelection;
        _roundManager.RoundFinished -= ShowResult;
    }

    /// <summary>
    /// Shows each bottle strength and the current intoxication.
    /// </summary>
    private void ShowPreview()
    {
        // Uses bottle order, so the shuffled glass positions stay secret
        for (int i = 0; i < _glasses.Length; i++)
        {
            _glasses[i].ShowStrength(_roundManager.Bottles[i].Strength);
        }

        _lockInButton.interactable = true;
        _statusText.text = $"You: {_roundManager.PlayerIntoxication} | Enemy: {_roundManager.EnemyIntoxication}";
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
        _statusText.text = isPlayerWin ? "You win!" : "You lose!";
    }
}