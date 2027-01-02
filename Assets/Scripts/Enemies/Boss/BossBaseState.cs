public abstract class BossBaseState
{
    public abstract void EnterState(BossStateManager enemy);
    public abstract void UpdateState(BossStateManager enemy);
    public abstract void FixedUpdateState(BossStateManager enemy);

    public virtual void OnAttack(BossStateManager enemy)
    {
    }
}
