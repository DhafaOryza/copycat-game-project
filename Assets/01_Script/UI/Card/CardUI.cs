using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _nameText;

    /// <summary>
    /// Shows the card and sets what happens on click.
    /// </summary>
    public void Initialize(CardData card, Action<CardData> onSelected)
    {
        _iconImage.sprite = card.Icon;
        _nameText.text = card.CardName;
        _button.onClick.AddListener(() => onSelected(card));
    }
}