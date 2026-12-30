using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class PlayerXPScript : MonoBehaviour
{
    [Header("Experience")]
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int playerLevel = 1;

    [Header("Level Requirements")]
    [SerializeField] private int baseXPRequired = 6;
    [SerializeField] private int xpIncreasePerLevel = 0;

    [SerializeField] private Image xpFill;
    [SerializeField] private TextMeshProUGUI xpText;

    public int CurrentXP => currentXP;
    public int PlayerLevel => playerLevel;
    public int XPRequired => baseXPRequired +
        (playerLevel - 1) * xpIncreasePerLevel;

    public event Action<int, int> OnXPChanged;
    public event Action<int> OnLevelUp;

    void Start()
    {
        UpdateXPDisplay();
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;
        while (currentXP >= XPRequired)
        {
            currentXP -= XPRequired;
            playerLevel++;

            OnLevelUp?.Invoke(playerLevel);
        }

        OnXPChanged?.Invoke(currentXP, XPRequired);

        UpdateXPDisplay();
    }

    private void UpdateXPDisplay()
    {
        if (xpFill == null)
        {
            Debug.LogError("XP fill image is not assigned.", this);
            return;
        }

        if (xpText == null)
        {
            Debug.LogError("XP text is not assigned.", this);
            return;
        }

        xpFill.fillAmount = XPRequired > 0
            ? (float)CurrentXP / XPRequired
            : 0f;
        xpText.text = CurrentXP.ToString() + "/" + XPRequired.ToString();
    }
}

