using UnityEngine;
public class AbilityInstance
{
    public AbilityData Data { get; private set; }

    public int Level { get; private set; } = 1;
    public bool IsMaxLevel => Level >= Data.levels.Length;

    public AbilityInstance(AbilityData data)
    {
        Data = data;
    }

    public AbilityLevelData CurrentStats =>
        Data.GetLevelData(Level);

    public bool LevelUp()
    {
        if (IsMaxLevel)
            return false;

        Level++;
        return true;
    }

    public void ResetLevel()
    {
        Level = 1;
    }
}
