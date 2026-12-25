
using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private CardDatabase cardDatabase;

    private PlayerXPScript playerExperience;
    private CardScript[] upgradeCards;
    private readonly Dictionary<CardStats, int> cardStacks =
        new Dictionary<CardStats, int>();

    private int pendingLevelUps = 0;

    private void Start()
    {
        playerExperience =
            FindAnyObjectByType<PlayerXPScript>();

        playerExperience.OnLevelUp += HandleLevelUp;

        if (abilityController == null)
            abilityController = FindAnyObjectByType<AbilityController>();

        SubscribeToUpgradeCards();
    }

    private void OnDestroy()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp -= HandleLevelUp;

        UnsubscribeFromUpgradeCards();
    }

    private void HandleLevelUp(int level)
    {
        pendingLevelUps++;

        if (!levelUpPanel.activeSelf)
        {
            ShowLevelUpPanel();
        }
    }

    private void ShowLevelUpPanel()
    {
        Time.timeScale = 0f;
        DisplayUpgradeOffers();
        levelUpPanel.SetActive(true);
    }

    private void DisplayUpgradeOffers()
    {
        if (upgradeCards == null || upgradeCards.Length == 0)
            return;

        CardStats[] cards = GenerateCards();
        for (int i = 0; i < upgradeCards.Length; i++)
        {
            if (i < cards.Length)
                upgradeCards[i].SetCard(cards[i]);
            else
                upgradeCards[i].SetCard(null);
        }
    }

    private CardStats[] GenerateCards()
    {
        List<CardStats> pool = new List<CardStats>();
        if (cardDatabase != null)
        {
            AddAvailableCards(pool, cardDatabase.baseCards);
            AddAvailableCards(pool, cardDatabase.meteorCards);
            AddAvailableCards(pool, cardDatabase.tiaraCards);
            AddAvailableCards(pool, cardDatabase.whirlCards);
        }

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            (pool[i], pool[randomIndex]) = (pool[randomIndex], pool[i]);
        }

        int offerCount = Mathf.Min(upgradeCards.Length, pool.Count);
        CardStats[] cards = new CardStats[offerCount];
        for (int i = 0; i < offerCount; i++)
            cards[i] = pool[i];

        return cards;
    }

    private void AddAvailableCards<T>(List<CardStats> pool, T[] cards)
        where T : CardStats
    {
        if (cards == null)
            return;

        foreach (T card in cards)
        {
            if (card == null)
                continue;

            int stacks = cardStacks.TryGetValue(card, out int value) ? value : 0;
            if (stacks >= card.maxStacks)
                continue;

            if (card.IsAvailable(abilityController))
                pool.Add(card);
        }
    }

    private void SubscribeToUpgradeCards()
    {
        upgradeCards = levelUpPanel.GetComponentsInChildren<CardScript>(true);

        foreach (CardScript card in upgradeCards)
        {
            card.CardSelected -= SelectUpgrade;
            card.CardSelected += SelectUpgrade;
        }
    }

    private void UnsubscribeFromUpgradeCards()
    {
        if (upgradeCards == null)
            return;

        foreach (CardScript card in upgradeCards)
        {
            if (card != null)
                card.CardSelected -= SelectUpgrade;
        }
    }

    public void SelectUpgrade(CardStats card)
    {
        if (card == null ||
            abilityController == null ||
            !card.TryApply(abilityController))
        {
            return;
        }

        int stacks = cardStacks.TryGetValue(card, out int value) ? value : 0;
        cardStacks[card] = stacks + 1;

        pendingLevelUps--;

        levelUpPanel.SetActive(false);

        if (pendingLevelUps > 0)
        {
            ShowLevelUpPanel();
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

}

