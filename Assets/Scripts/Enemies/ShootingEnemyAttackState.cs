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
        Debug.Log("TO DZIALA WOHOOO");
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
        hit = Physics2D.Raycast(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies"));
        if(hit)
        {
            damageTimer += Time.fixedDeltaTime;
            if(damageTimer < damageTimeInterval)
            {
                return;
            }
            hit.collider.gameObject.GetComponent<HealthScript>().GetHit(damage);
            if(hit.collider.CompareTag("Player"))
            {
                //hit.collider.gameObject.GetComponent<PlayerStateManager>()?.Stun(enemy.StunDuration);
            }
            damageTimer -= damageTimeInterval;
        }
        else
        {
            enemy.SwitchState(enemy.moveState);
        }
    }
}
