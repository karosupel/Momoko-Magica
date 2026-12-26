using UnityEngine;

public enum AbilityModifierType
{
    DamagePercent,
    RangePercent,
    CooldownPercent,
    DurationPercent,
    ProjectileCount,
    WallRicochet,
    PullStrengthPercent
}

[System.Serializable]
public class AbilityLevelData
{
    public float damage;
    public float range;
    public float cooldown;
    public float duration;

    public AbilityLevelData Clone()
    {
        return (AbilityLevelData)MemberwiseClone();
    }
}

[System.Serializable]
public class WhirlLevelData : AbilityLevelData
{
    public float pullAcceleration;
    public float pullAccelerationRate;
    public float damageInterval;
}

[System.Serializable]
public class TiaraLevelData : AbilityLevelData
{
    public float startSpeed;
    public float stunDuration;
    public int projectileCount = 1;
    public int wallRicochetCount;
}