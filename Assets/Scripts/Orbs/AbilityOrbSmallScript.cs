using UnityEngine;

public class AbilityOrbSmallScript : PickableScript
{
    public AbilityOrbSmallStats stats;
    private float abilityLevelAmount;

    public override float SpawnRate => stats != null ? stats.spawnRate : 0f;

    void Start()
    {
        abilityLevelAmount = stats != null ? stats.abilityLevelAmount : 0f;
    }

    public override void PickUp(GameObject player)
    {
        Debug.Log("Ability level amount increased by" + abilityLevelAmount + "!");
        Destroy(gameObject);
    }
}
