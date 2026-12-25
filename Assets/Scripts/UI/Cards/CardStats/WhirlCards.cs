using UnityEngine;

[CreateAssetMenu(fileName = "New Whirl Card", menuName = "Cards/Whirl Card")]
public class WhirlCards : CardStats
{
    public override bool IsAvailable(AbilityController abilityController)
    {
        if (abilityController == null)
            return false;

        foreach (AbilityInstance ability in abilityController.abilities)
        {
            if (ability != null && ability.Data is WhirlAbilityScript)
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
            if (ability != null && ability.Data is WhirlAbilityScript)
            {
                ability.AddModifier(modifierType, modifierValue);
                return true;
            }
        }

        return false;
    }
}
