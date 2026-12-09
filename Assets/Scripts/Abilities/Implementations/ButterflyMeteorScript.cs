using UnityEngine;

[CreateAssetMenu(
    fileName = "New Meteor Ability",
    menuName = "Abilities/Meteor"
)]
public class ButterflyMeteorScript : AbilityData
{
    public override void Activate(AbilityContext context, AbilityLevelData stats, Vector2 targetPosition, GameObject abilityVisualPrefab)
    {
        abilityVisualPrefab.GetComponent<ButterflyVisuals>().ShowExplosionVFX(stats.range);
        Collider2D[] enemies = Physics2D.OverlapCircleAll(targetPosition, stats.range, LayerMask.GetMask("Enemy"));
        foreach (Collider2D enemy in enemies)
        {
            enemy.GetComponent<HealthScript>()?.GetHit(stats.damage);
            enemy.GetComponent<EnemyStateManager>()?.Stun(stats.duration);
        }
    }
}
