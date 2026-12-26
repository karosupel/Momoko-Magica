using UnityEngine;

public class ShootingEnemyAttackState : EnemyBaseState
{
    private float damage;
    private float damageTimeInterval;
    private float damageTimer;
    private float attackRange;
    private Vector2 direction;
    private RaycastHit2D hit;
    public override void EnterState(EnemyStateManager enemy)
    {
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
        damage = enemy.Damage;
        damageTimeInterval = enemy.DamageTimeInterval;
        damageTimer = 0;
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
        if(hit)
        {
            if(hit.collider.gameObject.CompareTag("School"))
            {
                damageTimer += Time.fixedDeltaTime;
                if(damageTimer < damageTimeInterval)
                {
                    return;
                }
                hit.collider.gameObject.GetComponent<HealthScript>().GetHit(damage);
                damageTimer -= damageTimeInterval;
            }
        }
        else
        {
            enemy.SwitchState(enemy.moveState);
        }
    }
}
