using UnityEngine;

public class ShootingEnemyStateManager : EnemyStateManager
{
    ShootingScript shootingScript;

    public void StartShooting()
    {
        shootingScript.enabled = true;
    }

    public void StopShooting()
    {
        shootingScript.enabled = false;
    }
}
