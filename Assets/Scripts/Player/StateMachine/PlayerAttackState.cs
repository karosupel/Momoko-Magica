using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{
    private Animator animator;
    private Transform attackPoint;
    private LayerMask enemyLayer;
    private float attackRange;
    private float damageLight;
    private float damageHeavy;
    private float attackCooldown = 0.5f;
    private int comboCount;
    private float comboCooldown;

    private float stunLightDuration;
    private float stunHeavyDuration;
    
    public override void EnterState(PlayerStateManager player)
    {
        animator = player.GetComponent<Animator>();
        attackPoint = player.attackPoint;
        enemyLayer = player.enemyLayer;
        attackRange = player.AttackRange;
        damageLight = player.DamageLight;
        damageHeavy = player.DamageHeavy;
        attackCooldown = player.AttackCooldown;
        comboCooldown = player.ComboCooldown;
        comboCount = player.ComboCount;
        stunLightDuration = player.StunLightDuration;
        stunHeavyDuration = player.StunHeavyDuration;

        player.Direction = player.GetCardinalFacingDirection(player.Direction);
        player.AdjustAttackPointDirection(player.Direction);

        if (Time.time - player.LastAttackTime < attackCooldown)
        {
            player.SwitchState(player.idleState);
            return;
        }

        if (Time.time - player.LastComboTime > comboCooldown)
        {
            player.ComboCount = 1;
        }
        else
        {
            if (player.ComboCount < 3)
            {
                player.ComboCount++;
            }
            else
            {
                player.ComboCount = 1;
            }
        }
        player.LastAttackTime = Time.time;
        player.LastComboTime = Time.time;

        AttackEnemies();

        animator.SetFloat("InputX", player.Direction.x);
        animator.SetFloat("InputY", player.Direction.y);
        animator.SetFloat("LastInputX", player.Direction.x);
        animator.SetFloat("LastInputY", player.Direction.y);
        animator.SetFloat("FacingDirectionX", player.Direction.x);
        animator.SetFloat("FacingDirectionY", player.Direction.y);

        animator.SetInteger("ComboCount", player.ComboCount);
        animator.SetTrigger("Attack");
    }

    public override void UpdateState(PlayerStateManager player)
    {
        
    }

    private void AttackEnemies()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(new Vector2(attackPoint.transform.position.x, attackPoint.transform.position.y), attackRange, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
            if(comboCount > 2)
            {
                enemy.gameObject.GetComponent<HealthScript>().GetHit(damageHeavy);
                //enemy.gameObject.GetComponent<EnemyStateManager>()?.Stun(stunHeavyDuration);
            }
            else
            {
                enemy.gameObject.GetComponent<HealthScript>().GetHit(damageLight);
                //enemy.gameObject.GetComponent<EnemyStateManager>()?.Stun(stunLightDuration);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.DrawWireSphere(new Vector2(attackPoint.transform.position.x, attackPoint.transform.position.y), attackRange);
    }

    
}
