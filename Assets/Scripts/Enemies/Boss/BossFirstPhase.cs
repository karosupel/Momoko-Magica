using UnityEngine;

public class BossFirstPhase : BossBaseState
{
    private float attackTimer;
    private float cooldown;

    public override void EnterState(BossStateManager enemy)
    {
        cooldown = enemy.firstPhaseCooldown;
        attackTimer = cooldown;
    }

    public override void UpdateState(BossStateManager enemy)
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= Mathf.Max(0.01f, cooldown))
            OnAttack(enemy);
    }

    public override void FixedUpdateState(BossStateManager enemy)
    {
        
    }

    public override void OnAttack(BossStateManager enemy)
    {
        attackTimer = 0f;
        enemy.FirstPhaseAttack();
        enemy.RegisterAttack();
    }
}
