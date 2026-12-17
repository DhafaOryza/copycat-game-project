using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardHandUI : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private CardUI _cardPrefab;
    [SerializeField] private Transform _cardContainer;
    [SerializeField] private GameObject _descriptionPanel;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Button _useButton;
    [SerializeField] private Button _skipButton;
    [SerializeField] private GameObject _tableViewRoot;

    private CardData _selectedCard;

    /// <summary>
    /// Connects the use button and round events. Called by PlayerUI.
    /// </summary>
    public void Initialize()
    {
        _useButton.onClick.AddListener(UseSelectedCard);
        _skipButton.onClick.AddListener(Close);

        _roundManager.HandChanged += Rebuild;
        _roundManager.TurnStarted += Close;
        _roundManager.SelectionStarted += Open;
        _roundManager.RoundFinished += HandleRoundFinished;

        Close();
    }

    private void OnDestroy()
    {
        _roundManager.HandChanged -= Rebuild;
        _roundManager.TurnStarted -= Close;
        _roundManager.SelectionStarted -= Open;
        _roundManager.RoundFinished -= HandleRoundFinished;
    }

    /// <summary>
    /// Recreates the card list from the current hand.
    /// </summary>
    private void Rebuild()
    {
        foreach (Transform child in _cardContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (CardData card in _roundManager.Hand)
        {
            CardUI cardUI = Instantiate(_cardPrefab, _cardContainer);
            cardUI.Initialize(card, Select);
        }

        _selectedCard = null;
        _descriptionPanel.SetActive(false);
    }

    /// <summary>
    /// Shows the description of the clicked card.
    /// </summary>
    private void Select(CardData card)
    {
        _selectedCard = card;
        _titleText.text = card.CardName;
        _descriptionText.text = card.Description;
        _descriptionPanel.SetActive(true);
        RefreshUseButton();
    }

    /// <summary>
    /// Shows the card hand and hides the table.
    /// </summary>
    private void Open()
    {
        // Nothing to choose, so stay on the table
        if (_roundManager.Hand.Count == 0) return;

        _selectedCard = null;
        _descriptionPanel.SetActive(false);
        _useButton.interactable = false;

        _tableViewRoot.SetActive(false);
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Hides the card hand and returns to the table.
    /// </summary>
    private void Close()
    {
        gameObject.SetActive(false);
        _tableViewRoot.SetActive(true);
    }

    /// <summary>
    /// Returns to the table, then uses the selected card.
    /// </summary>
    private void UseSelectedCard()
    {
        Close();
        _roundManager.UseCard(_selectedCard);
    }

    private void RefreshUseButton() => _useButton.interactable = _roundManager.CanUseCard;

    private void HandleRoundFinished(bool isPlayerWin) => Close();
}