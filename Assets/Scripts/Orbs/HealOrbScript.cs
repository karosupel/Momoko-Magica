using UnityEngine;

public class HealOrbScript : PickableScript
{
    public int healAmount;

    public override void PickUp(GameObject player)
    {
        var health = player.GetComponentInParent<PlayerHealthScript>();
        if (health == null)
        {
            Debug.LogError("PlayerHealthScript not found.", player);
            return;
        }

        health.Heal(healAmount);
        Destroy(gameObject);
    }
}
