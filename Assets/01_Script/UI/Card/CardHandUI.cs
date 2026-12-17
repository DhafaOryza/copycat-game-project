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

    private CardData _selectedCard;

    /// <summary>
    /// Connects the use button and round events. Called by PlayerUI.
    /// </summary>
    public void Initialize()
    {
        _useButton.onClick.AddListener(UseSelectedCard);

        _roundManager.HandChanged += Rebuild;
        _roundManager.TurnStarted += RefreshUseButton;
        _roundManager.SelectionStarted += RefreshUseButton;
        _roundManager.RoundFinished += HandleRoundFinished;

        _descriptionPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        _roundManager.HandChanged -= Rebuild;
        _roundManager.TurnStarted -= RefreshUseButton;
        _roundManager.SelectionStarted -= RefreshUseButton;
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

    private void UseSelectedCard() => _roundManager.UseCard(_selectedCard);

    private void RefreshUseButton() => _useButton.interactable = _roundManager.CanUseCard;

    private void HandleRoundFinished(bool isPlayerWin) => _descriptionPanel.SetActive(false);
}