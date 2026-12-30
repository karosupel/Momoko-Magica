using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class DayOverManager : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI moneyText;

    private void OnEnable()
    {
        if (timeManager == null)
            return;

        timeManager.OnDayFinished += UpdateTexts;

        if (timeManager.CurrentSummary.HasValue)
            UpdateTexts(timeManager.CurrentSummary.Value);
    }

    private void OnDisable()
    {
        if (timeManager != null)
            timeManager.OnDayFinished -= UpdateTexts;
    }

    private void UpdateTexts(DaySummary summary)
    {
        timeText.text = "Your time: " + summary.FormattedTime;
        moneyText.text = "You earned: " + summary.Reward.ToString();
    }
}
