using System.Collections.Generic;
using UnityEngine;

public class AbilityInstance
{
    public AbilityData Data { get; private set; }

    public int Level { get; private set; } = 1;
    public bool IsMaxLevel => Level >= Data.levels.Length;

    private float cooldownEndTime;
    private float cooldownDuration;

    public bool IsReady => Time.time >= cooldownEndTime;
    public float RemainingCooldown => Mathf.Max(0f, cooldownEndTime - Time.time);
    public float CooldownProgress
    {
        get
        {
            if (cooldownDuration <= 0f)
                return 1f;

            return Mathf.Clamp01(1f - RemainingCooldown / cooldownDuration);
        }
    }

    public IReadOnlyDictionary<AbilityModifierType, float> Modifiers => modifiers;
    private readonly Dictionary<AbilityModifierType, float> modifiers =
        new Dictionary<AbilityModifierType, float>();

    public AbilityInstance(AbilityData data)
    {
        Data = data;
    }

    public AbilityLevelData CurrentStats
    {
        get
        {
            AbilityLevelData stats = Data.GetLevelData(Level).Clone();

            float damagePercent = GetModifier(AbilityModifierType.DamagePercent);
            float rangePercent = GetModifier(AbilityModifierType.RangePercent);
            float cooldownPercent = GetModifier(AbilityModifierType.CooldownPercent);
            float durationPercent = GetModifier(AbilityModifierType.DurationPercent);

            stats.damage *= 1f + damagePercent / 100f;
            stats.range *= 1f + rangePercent / 100f;
            stats.cooldown = Mathf.Max(0f, stats.cooldown * (1f - cooldownPercent / 100f));
            stats.duration *= 1f + durationPercent / 100f;

            if (stats is WhirlLevelData whirlStats)
            {
                float pullPercent = GetModifier(AbilityModifierType.PullStrengthPercent);
                whirlStats.pullAcceleration *= 1f + pullPercent / 100f;
            }

            if (stats is TiaraLevelData tiaraStats)
            {
                tiaraStats.projectileCount =
                    Mathf.Max(1, tiaraStats.projectileCount +
                    Mathf.RoundToInt(GetModifier(AbilityModifierType.ProjectileCount)));
                tiaraStats.wallRicochetCount =
                    Mathf.Max(0, tiaraStats.wallRicochetCount +
                    Mathf.RoundToInt(GetModifier(AbilityModifierType.WallRicochet)));
            }

            return stats;
        }
    }

    public float GetModifier(AbilityModifierType type)
    {
        return modifiers.TryGetValue(type, out float value) ? value : 0f;
    }

    public void AddModifier(AbilityModifierType type, float value)
    {
        if (modifiers.TryGetValue(type, out float current))
            modifiers[type] = current + value;
        else
            modifiers[type] = value;
    }

    public bool LevelUp()
    {
        if (IsMaxLevel)
            return false;

        Level++;
        return true;
    }

    public bool TryActivate(
        AbilityContext context,
        Vector2 targetPosition,
        GameObject abilityVisualPrefab)
    {
        if (!IsReady)
            return false;

        AbilityLevelData stats = CurrentStats;
        Data.Activate(context, stats, targetPosition, abilityVisualPrefab);
        cooldownDuration = Mathf.Max(0f, stats.cooldown);
        cooldownEndTime = Time.time + cooldownDuration;
        return true;
    }

    public void ResetLevel()
    {
        Level = 1;
        modifiers.Clear();
        cooldownEndTime = 0f;
        cooldownDuration = 0f;
    }
}
