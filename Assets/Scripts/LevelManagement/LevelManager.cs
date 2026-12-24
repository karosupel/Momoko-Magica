
using UnityEngine;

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
        levelUpPanel.SetActive(true);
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

    public void SelectUpgrade(int abilityIndex)
    {
        if (abilityController == null ||
            !abilityController.TryUpgradeAbility(abilityIndex))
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

    // Pozostawiono dla Buttonów, które nie przekazują konkretnego indeksu.
    public void SelectUpgrade()
    {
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

