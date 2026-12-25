using UnityEngine;

[CreateAssetMenu(fileName = "New Tiara Card", menuName = "Cards/Tiara Card")]
public class TiaraCards : CardStats
{
    public override bool IsAvailable(AbilityController abilityController)
    {
        if (abilityController == null)
            return false;

        foreach (AbilityInstance ability in abilityController.abilities)
        {
            if (ability != null && ability.Data is TiaraBoomerangScript)
                return true;
        }

        return false;
    }

    public override bool TryApply(AbilityController abilityController)
    {
        if (abilityController == null)
            return false;

        foreach (AbilityInstance ability in abilityController.abilities)
        {
            if (ability != null && ability.Data is TiaraBoomerangScript)
            {
                ability.AddModifier(modifierType, modifierValue);
                return true;
            }
        }

        return false;
    }
}
