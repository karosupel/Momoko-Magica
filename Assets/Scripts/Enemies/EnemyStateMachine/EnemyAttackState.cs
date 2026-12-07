using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        Debug.Log("Enemy attack state");
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void FixedUpdateState(EnemyStateManager enemy)
    {
        
    }
}
