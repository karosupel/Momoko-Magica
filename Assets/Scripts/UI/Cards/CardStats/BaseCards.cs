using UnityEngine;

[CreateAssetMenu(fileName = "New Base Card", menuName = "Cards/Base Card")]
public class BaseCards : CardStats
{
    public override bool TryApply(AbilityController abilityController)
    {
        if (abilityController == null)
            return false;

        GameObject player = abilityController.gameObject;
        PlayerStateManager playerState =
            player.GetComponent<PlayerStateManager>();
        PlayerHealthScript playerHealth =
            player.GetComponent<PlayerHealthScript>();

        switch (playerModifierType)
        {
            case PlayerModifierType.MaxHealth:
                if (playerHealth == null)
                    return false;
                playerHealth.AddMaxHealth(playerModifierValue);
                return true;

            case PlayerModifierType.MovementSpeed:
                if (playerState == null)
                    return false;
                playerState.MoveSpeed =
                    playerState.MoveSpeed * (1f + playerModifierValue / 100f);
                return true;

            case PlayerModifierType.BaseDamage:
                if (playerState == null)
                    return false;
                playerState.DamageLight *= 1f + playerModifierValue / 100f;
                playerState.DamageHeavy *= 1f + playerModifierValue / 100f;
                return true;
        }

        return false;
    }
}
