using UnityEngine;

public class EnemyStunnedState : EnemyBaseState
{
    public EnemyBaseState previousState;
    public float stunDuration;
    private float stunTimer = 0f;
    public override void EnterState(EnemyStateManager enemy)
    {
        stunTimer = 0f;
        Debug.Log("enemy stunned");
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        stunTimer += Time.deltaTime;
        if(stunTimer >= stunDuration)
        {
            enemy.SwitchState(previousState);
        }
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        
    }
}
