using UnityEngine;

public class HealOrbScript : PickableScript
{
    public HealOrbStats stats;
    private float healAmount;
    private float spawnRate;

    void Start()
    {
        healAmount = stats.healAmount;
        spawnRate = stats.spawnRate;
    }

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
