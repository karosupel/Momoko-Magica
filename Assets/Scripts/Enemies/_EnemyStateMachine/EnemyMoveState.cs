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
    private bool hit;
    public override void EnterState(EnemyStateManager enemy)
    {
        speed = enemy.Speed;
        frequency = enemy.Frequency;
        magnitude = enemy.Magnitude;
        attackRange = enemy.AttackRange;
        direction = enemy.direction;
        rb = enemy.GetComponent<Rigidbody2D>();
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        rb.linearVelocity = magnitude * Mathf.Ceil(Mathf.Sin(frequency * Time.time)) * direction * speed;
        hit = RaycastAttackCone(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies")).collider != null;
        if(hit)
        {
            enemy.SwitchState(enemy.AttackState);
        }
    }
}
