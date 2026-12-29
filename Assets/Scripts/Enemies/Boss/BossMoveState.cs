using UnityEngine;

public class BossMoveState : BossBaseState
{
    float yToStop = 0f; //na którym y ma sie zatrzymać i zacząć atakować
    float yToPlayEnterAnimation;
    float speed = 1f;
    float frequency = 6f;
    public override void EnterState(BossStateManager boss)
    {
        yToStop = boss.yToStop;
    }

    public override void UpdateState(BossStateManager enemy)
    {

    }

    public override void FixedUpdateState(BossStateManager enemy)
    {
        
    }
}
