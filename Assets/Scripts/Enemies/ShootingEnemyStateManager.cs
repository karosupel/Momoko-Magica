using UnityEngine;

public class ShootingEnemyStateManager : EnemyStateManager
{
    ShootingScript shootingScript;
    public override EnemyBaseState AttackState { get; } = new ShootingEnemyAttackState();

    public void StartShooting()
    {
        shootingScript.enabled = true;
    }

    public void StopShooting()
    {
        shootingScript.enabled = false;
    }
}
