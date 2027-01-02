using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public readonly struct DaySummary
    {
        public float ElapsedSeconds { get; }
        public string FormattedTime { get; }
        public int Reward { get; }

        public DaySummary(float elapsedSeconds, string formattedTime, int reward)
        {
            ElapsedSeconds = elapsedSeconds;
            FormattedTime = formattedTime;
            Reward = reward;
        }
    }

public class TimeManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;

    private float startTime;
    private float elapsedSeconds;
    private bool isTimerRunning;

    [Header("Money")]
    [SerializeField] private float referenceSeconds = 180f;
    [SerializeField] private int rewardAtReferenceTime = 100;
    [SerializeField] private int minimumReward = 10;
    [SerializeField] private int rewardCeiling = 500;

    public event Action<DaySummary> OnDayFinished;

    public DaySummary? CurrentSummary { get; private set; }

    private void Start()
    {
        startTime = Time.unscaledTime;
        isTimerRunning = true;
        UpdateTimeDisplay();

        WaveManagerScript.Instance.OnDayOver += HandleDayOver;
    }

    private void Update()
    {
        if (!isTimerRunning)
            return;

        elapsedSeconds = Time.unscaledTime - startTime;
        UpdateTimeDisplay();
    }

    private void UpdateTimeDisplay()
    {
        int totalSeconds = Mathf.FloorToInt(elapsedSeconds);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timeText.text = $"{minutes:00}:{seconds:00}";
    }

    private void OnDestroy()
    {
        if (WaveManagerScript.Instance != null)
            WaveManagerScript.Instance.OnDayOver -= HandleDayOver;
    }

    private void HandleDayOver()
    {
        isTimerRunning = false;

        elapsedSeconds = Time.unscaledTime - startTime;
        int reward = ConvertTimeToMoney(elapsedSeconds);

        string formattedTime = FormatTime(elapsedSeconds);

        var summary = new DaySummary(
            elapsedSeconds,
            formattedTime,
            reward);

        CurrentSummary = summary;
        OnDayFinished?.Invoke(summary);
    }

    public static string FormatTime(float seconds)
    {
        int totalSeconds = Mathf.FloorToInt(seconds);
        int minutes = totalSeconds / 60;
        int secondsPart = totalSeconds % 60;

        return $"{minutes:00}:{secondsPart:00}";
    }

    public int ConvertTimeToMoney(float elapsedSeconds)
    {
        if (elapsedSeconds <= 0f)
            return rewardCeiling;

        float reward =
            rewardAtReferenceTime *
            referenceSeconds /
            elapsedSeconds;

        return Mathf.Clamp(
            Mathf.RoundToInt(reward),
            minimumReward,
            rewardCeiling);
    }
}
