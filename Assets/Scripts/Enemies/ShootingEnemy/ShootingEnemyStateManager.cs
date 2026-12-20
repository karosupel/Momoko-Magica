using UnityEngine;

public class ShootingEnemyStateManager : EnemyStateManager
{
    [SerializeField] private ShootingEnemyStats shootingEnemyStats;
    public override EnemyStatistics enemyStats => shootingEnemyStats;
    private ShootingScript shootingScript;
    public override EnemyBaseState AttackState { get; } = new ShootingEnemyAttackState();

    protected override void Start()
    {
        base.Start();

        shootingScript = GetComponent<ShootingScript>();
        if (shootingScript == null)
        {
            Debug.LogError("ShootingEnemyStateManager requires a ShootingScript.", this);
            return;
        }

        shootingScript.Configure(shootingEnemyStats);
    }

    public void StartShooting()
    {
        shootingScript.enabled = true;
    }

    public void StopShooting()
    {
        shootingScript.enabled = false;
    }
}
