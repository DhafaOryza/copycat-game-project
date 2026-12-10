using System.Collections.Generic;
using UnityEngine;

public class SkillDeck : MonoBehaviour
{
    [Header("Containers")]
    [SerializeField] private Transform cardContainer;
    [SerializeField] private SkillCardView cardPrefab;

    [Header("Starting Cards")]
    [SerializeField] private List<SkillCardDataSO> startingCards = new List<SkillCardDataSO>();

    private readonly List<SkillCardView> activeCards = new List<SkillCardView>();

    private void Start()
    {
        InitializeDeck(startingCards);
    }

    public void InitializeDeck(List<SkillCardDataSO> cards)
    {
        ClearDeck();

        if (cards == null || cardPrefab == null || cardContainer == null) return;

        for (int i = 0; i < cards.Count; i++)
        {
            AddCard(cards[i]);
        }
    }

    public SkillCardView AddCard(SkillCardDataSO cardData)
    {
        if (cardData == null || cardPrefab == null) return null;

        SkillCardView card = Instantiate(cardPrefab, cardContainer);
        card.Setup(cardData);
        activeCards.Add(card);
        return card;
    }

    public void ClearDeck()
    {
        for (int i = 0; i < activeCards.Count; i++)
        {
            if (activeCards[i] != null)
            {
                Destroy(activeCards[i].gameObject);
            }
        }
        activeCards.Clear();
    }
}