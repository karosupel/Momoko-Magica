using UnityEngine;

public abstract class BossBaseState : MonoBehaviour
{
    public abstract void EnterState(BossStateManager enemy);
    public abstract void UpdateState(BossStateManager enemy);
    public abstract void FixedUpdateState(BossStateManager enemy);

    public virtual void OnAttack(BossStateManager enemy)
    {
    }
}
