using UnityEngine;

[CreateAssetMenu(
    fileName = "New Meteor Ability",
    menuName = "Abilities/Meteor"
)]
public class ButterflyMeteorScript : AbilityData
{
    public override void Activate(AbilityContext context, AbilityLevelData stats, Vector2 targetPosition, GameObject abilityVisualPrefab)
    {
        abilityVisualPrefab.GetComponent<ButterflyVisuals>().ShowExplosionVFX(targetPosition, stats.range);
        Collider2D[] enemies = Physics2D.OverlapCircleAll(targetPosition, stats.range, LayerMask.GetMask("Enemy"));
        foreach (Collider2D enemy in enemies)
        {
            Vector2 hitDirection = targetPosition - (Vector2)enemy.transform.position;
            enemy.GetComponent<HealthScript>()?.GetHit(stats.damage, new DamageInfo(hitDirection));
            enemy.GetComponent<EnemyStateManager>()?.Stun(stats.duration);
        }
    }
}
