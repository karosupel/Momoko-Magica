using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    private float damage;
    private float damageTimeInterval;
    private float damageTimer;
    private float attackRange;
    private Vector2 direction;
    private RaycastHit2D hit;
    private Rigidbody2D rb;
    public override void EnterState(EnemyStateManager enemy)
    {
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
        damage = enemy.Damage;
        damageTimeInterval = enemy.DamageTimeInterval;
        damageTimer = 0;
        rb = enemy.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        rb.linearVelocity = Vector2.zero;

        if (!enemy.HasPassedEnemyTrigger)
        {
            enemy.SwitchState(enemy.moveState);
            return;
        }

        hit = RaycastAttackCone(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies"));
        if(hit.collider != null)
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
