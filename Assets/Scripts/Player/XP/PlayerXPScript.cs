using UnityEngine;
using System;

public class PlayerXPScript : MonoBehaviour
{
    [Header("Experience")]
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int playerLevel = 1;

    [Header("Level Requirements")]
    [SerializeField] private int baseXPRequired = 6;
    [SerializeField] private int xpIncreasePerLevel = 0;

    public int CurrentXP => currentXP;
    public int PlayerLevel => playerLevel;
    public int XPRequired => baseXPRequired +
        (playerLevel - 1) * xpIncreasePerLevel;

    public event Action<int, int> OnXPChanged;
    public event Action<int> OnLevelUp;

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
        Debug.Log("current xp: " + currentXP);
    }
}

