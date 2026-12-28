using Unity.VisualScripting;
using UnityEngine;

public class EnemyMoveState : EnemyBaseState
{
    private float speed;
    private float frequency;
    private float magnitude;
    private float attackRange;
    private Vector2 direction;
    public Rigidbody2D rb;
    private Collider2D enemyCollider;
    private readonly RaycastHit2D[] enemyHits = new RaycastHit2D[8];
    private ContactFilter2D enemyFilter;
    private bool hit;

    public override void OnAttack(EnemyStateManager enemy)
    {
        if (enemy.HasPassedEnemyTrigger &&
            enemy.TryGetComponent(out ShootingScript shootingScript))
        {
            shootingScript.Shoot();
        }
    }
    public override void EnterState(EnemyStateManager enemy)
    {
        speed = enemy.Speed;
        frequency = enemy.Frequency;
        magnitude = enemy.Magnitude;
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
        rb = enemy.GetComponent<Rigidbody2D>();
        enemyCollider = enemy.GetComponent<Collider2D>();
        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        enemyFilter.useTriggers = true;
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        Vector2 desiredVelocity = magnitude * Mathf.Ceil(Mathf.Sin(frequency * Time.time)) * direction * speed;
        bool blockedByEnemy = desiredVelocity.sqrMagnitude > 0f
            && IsBlockedByEnemy(desiredVelocity, enemy.EnemyStopDistance);
        rb.linearVelocity = blockedByEnemy ? Vector2.zero : desiredVelocity;

        if (!enemy.HasPassedEnemyTrigger)
            return;

        hit = RaycastAttackCone(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies")).collider != null;
        if(hit)
        {
            enemy.SwitchState(enemy.AttackState);
        }
    }

    private bool IsBlockedByEnemy(Vector2 desiredVelocity, float stopDistance)
    {
        float castDistance = stopDistance + desiredVelocity.magnitude * Time.fixedDeltaTime;
        int hitCount = enemyCollider.Cast(desiredVelocity.normalized, enemyFilter, enemyHits, castDistance);

        for (int i = 0; i < hitCount; i++)
        {
            if (enemyHits[i].rigidbody != rb)
                return true;
        }

        return false;
    }
}
