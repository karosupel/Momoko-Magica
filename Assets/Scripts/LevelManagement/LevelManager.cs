
using UnityEngine;
using System.Collections.Generic;

public class UpgradeOffer
{
    public int AbilityIndex;
    public AbilityModifierType ModifierType;
    public float Value;
    public string Title;
    public string Description;
}

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private AbilityController abilityController;

    private PlayerXPScript playerExperience;
    private CardScript[] upgradeCards;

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

        UpgradeOffer[] offers = GenerateUpgradeOffers();
        for (int i = 0; i < upgradeCards.Length; i++)
        {
            if (i < offers.Length)
                upgradeCards[i].SetOffer(offers[i]);
            else
                upgradeCards[i].SetOffer(null);
        }
    }

    private UpgradeOffer[] GenerateUpgradeOffers()
    {
        List<UpgradeOffer> pool = new List<UpgradeOffer>();

        for (int abilityIndex = 0; abilityIndex < abilityController.abilities.Length; abilityIndex++)
        {
            AbilityInstance ability = abilityController.abilities[abilityIndex];
            if (ability == null)
                continue;

            pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.DamagePercent, 15f,
                "Większe obrażenia", "+15% obrażeń"));
            pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.RangePercent, 15f,
                "Większy zasięg", "+15% zasięgu"));
            pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.CooldownPercent, 10f,
                "Krótki cooldown", "-10% czasu odnowienia"));

            if (ability.Data is TiaraBoomerangScript)
            {
                pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.ProjectileCount, 1f,
                    "Druga tiara", "+1 pocisk"));
                pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.WallRicochet, 1f,
                    "Odskok od ścian", "+1 odbicie"));
            }
            else if (ability.Data is WhirlAbilityScript)
            {
                pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.DurationPercent, 20f,
                    "Dłuższy wir", "+20% czasu działania"));
                pool.Add(CreateOffer(abilityIndex, ability, AbilityModifierType.PullStrengthPercent, 20f,
                    "Silniejsze przyciąganie", "+20% siły przyciągania"));
            }
        }

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            (pool[i], pool[randomIndex]) = (pool[randomIndex], pool[i]);
        }

        int offerCount = Mathf.Min(upgradeCards.Length, pool.Count);
        UpgradeOffer[] offers = new UpgradeOffer[offerCount];
        for (int i = 0; i < offerCount; i++)
            offers[i] = pool[i];

        return offers;
    }

    private UpgradeOffer CreateOffer(
        int abilityIndex,
        AbilityInstance ability,
        AbilityModifierType modifierType,
        float value,
        string title,
        string description)
    {
        string abilityName = ability.Data.abilityName;
        return new UpgradeOffer
        {
            AbilityIndex = abilityIndex,
            ModifierType = modifierType,
            Value = value,
            Title = title,
            Description = $"{abilityName}: {description}"
        };
    }

    private void SubscribeToUpgradeCards()
    {
        upgradeCards = levelUpPanel.GetComponentsInChildren<CardScript>(true);

        foreach (CardScript card in upgradeCards)
        {
            card.UpgradeSelected -= SelectUpgrade;
            card.UpgradeSelected += SelectUpgrade;
        }
    }

    private void UnsubscribeFromUpgradeCards()
    {
        if (upgradeCards == null)
            return;

        foreach (CardScript card in upgradeCards)
        {
            if (card != null)
                card.UpgradeSelected -= SelectUpgrade;
        }
    }

    public void SelectUpgrade(UpgradeOffer offer)
    {
        if (offer == null ||
            abilityController == null ||
            !abilityController.TryApplyUpgrade(
                offer.AbilityIndex,
                offer.ModifierType,
                offer.Value))
        {
            return;
        }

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

