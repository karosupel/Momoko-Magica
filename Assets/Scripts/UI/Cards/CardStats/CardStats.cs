using UnityEngine;

public enum PlayerModifierType
{
    None,
    MaxHealth,
    MovementSpeed,
    BaseDamage
}

public abstract class CardStats : ScriptableObject
{
    [Header("Card")]
    public string cardName;
    [TextArea] public string description;
    public Sprite icon;
    public int maxStacks = 1;

    [Header("Ability upgrade")]
    public AbilityModifierType modifierType;
    public float modifierValue;

    [Header("Player upgrade")]
    public PlayerModifierType playerModifierType = PlayerModifierType.None;
    public float playerModifierValue;

    public virtual bool IsAvailable(AbilityController abilityController)
    {
        return abilityController != null;
    }

    public abstract bool TryApply(AbilityController abilityController);
}
