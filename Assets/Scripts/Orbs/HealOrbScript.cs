using UnityEngine;

public class HealOrbScript : PickableScript
{
    public HealOrbStats stats;
    private float healAmount;

    public override float SpawnRate => stats != null ? stats.spawnRate : 0f;

    void Start()
    {
        healAmount = stats != null ? stats.healAmount : 0f;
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
