using UnityEngine;

[CreateAssetMenu(fileName = "New Meteor Card", menuName = "Cards/Meteor Card")]
public class MeteorCards : CardStats
{
    public override bool IsAvailable(AbilityController abilityController)
    {
        if (abilityController == null)
            return false;

        foreach (AbilityInstance ability in abilityController.abilities)
        {
            if (ability != null && ability.Data is ButterflyMeteorScript)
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
            if (ability != null && ability.Data is ButterflyMeteorScript)
            {
                ability.AddModifier(modifierType, modifierValue);
                return true;
            }
        }

        return false;
    }
}
