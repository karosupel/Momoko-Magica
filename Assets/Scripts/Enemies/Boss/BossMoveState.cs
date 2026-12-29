using UnityEngine;

public class BossMoveState : BossBaseState
{
    private float yToStop;
    private float speed;
    private float frequency;
    private Rigidbody2D rb;

    public override void EnterState(BossStateManager boss)
    {
        yToStop = boss.yToStop;
        speed = boss.speed;
        frequency = boss.frequency;
        rb = boss.rb;
    }

    public override void UpdateState(BossStateManager enemy)
    {
        if (enemy.transform.position.y < yToStop)
        {
            rb.linearVelocity = Vector2.zero;
            enemy.CompleteIntro();
            return;
        }

        Vector2 desiredVelocity = Mathf.Ceil(Mathf.Sin(frequency * Time.time)) * Vector2.down * speed;
        rb.linearVelocity = desiredVelocity;
    }

    public override void FixedUpdateState(BossStateManager enemy)
    {
        
    }
}
