using UnityEngine;

public class ShootingEnemyAttackState : EnemyBaseState
{
    private float attackRange;
    private Vector2 direction;
    private RaycastHit2D hit;
    private Rigidbody2D rb;
    public override void EnterState(EnemyStateManager enemy)
    {
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
        rb = enemy.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        rb.linearVelocity = Vector2.zero;

        if (!enemy.HasPassedEnemyTrigger &&
            enemy is ShootingEnemyStateManager shootingEnemy &&
            !shootingEnemy.IsTopStacked)
        {
            enemy.SwitchState(enemy.moveState);
            return;
        }

        hit = Physics2D.Raycast(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies"));
        if (!hit)
        {
            bool isTopStacked = enemy is ShootingEnemyStateManager topEnemy &&
                topEnemy.IsTopStacked;

            if (!isTopStacked)
                enemy.SwitchState(enemy.moveState);
        }
    }
}
