using UnityEngine;

public class AbilityOrbSmallScript : PickableScript
{
    public AbilityOrbSmallStats stats;
    private int abilityLevelAmount;

    public override float SpawnRate => stats != null ? stats.spawnRate : 0f;

    void Start()
    {
        abilityLevelAmount = stats != null ? stats.abilityLevelAmount : 0;
    }

    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerXPScript>().AddExperience(abilityLevelAmount);
        Destroy(gameObject);
    }
}
