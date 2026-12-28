using UnityEngine;

public class ShootingEnemyAttackState : EnemyBaseState
{
    private float attackRange;
    private Vector2 direction;
    private RaycastHit2D hit;
    public override void EnterState(EnemyStateManager enemy)
    {
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        if (!enemy.HasPassedEnemyTrigger)
        {
            enemy.SwitchState(enemy.moveState);
            return;
        }

        hit = Physics2D.Raycast(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies"));
        if (!hit)
        {
            enemy.SwitchState(enemy.moveState);
        }
    }

    public override void OnAttack(EnemyStateManager enemy)
    {
        if (!enemy.HasPassedEnemyTrigger)
            return;

        if (enemy.TryGetComponent(out ShootingScript shootingScript))
            shootingScript.Shoot();
    }
}
