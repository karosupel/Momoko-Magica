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

    [SerializeField] Slider xpSlider;
    private TextMeshProUGUI xpText;

    public int CurrentXP => currentXP;
    public int PlayerLevel => playerLevel;
    public int XPRequired => baseXPRequired +
        (playerLevel - 1) * xpIncreasePerLevel;

    public event Action<int, int> OnXPChanged;
    public event Action<int> OnLevelUp;

    void Start()
    {
        xpSlider.maxValue = XPRequired;
        xpSlider.value = CurrentXP;

        xpText = xpSlider.GetComponentInChildren<TextMeshProUGUI>();
        xpText.text = CurrentXP.ToString() + "/" + XPRequired.ToString();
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

        xpSlider.maxValue = XPRequired;
        xpSlider.value = CurrentXP;
        xpText.text = CurrentXP.ToString() + "/" + XPRequired.ToString();
    }
}

