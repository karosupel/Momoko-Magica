
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject levelUpPanel;

    private PlayerXPScript playerExperience;

    private int pendingLevelUps = 0;

    private void Start()
    {
        playerExperience =
            FindAnyObjectByType<PlayerXPScript>();

        playerExperience.OnLevelUp += HandleLevelUp;
    }

    private void OnDestroy()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp -= HandleLevelUp;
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

