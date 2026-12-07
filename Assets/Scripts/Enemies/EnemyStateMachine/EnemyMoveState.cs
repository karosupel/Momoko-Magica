using UnityEngine;

public class EnemyMoveState : EnemyBaseState
{
    private float speed;
    private float frequency;
    private float magnitude;
    private float attackRange;
    private Vector2 direction;
    private Rigidbody2D rb;
    private RaycastHit2D hit;
    public override void EnterState(EnemyStateManager enemy)
    {
        Debug.Log("enter move state");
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
        hit = Physics2D.Raycast(enemy.transform.position, direction, attackRange, LayerMask.GetMask("AttackableByEnemies")); //potem podmienic na attack range
        if(hit)
        {
            Debug.Log("hit: " + hit.collider.name);
            enemy.SwitchState(enemy.attackState);
        }
    }
}
