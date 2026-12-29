using System;
using UnityEngine;

public class BossHealthScript : EnemyHealthScript
{
    public event Action SecondPhaseStarted;

    private bool isDead;
    private bool secondPhaseStarted;
    private BossStateManager stateManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected new void Start()
    {
        base.Start();
        stateManager = GetComponent<BossStateManager>();
        if (stateManager == null)
            Debug.LogError("BossHealthScript requires BossStateManager.", this);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public override void GetHit(float amount, DamageInfo? damageInfo = null)
    {
        if (isDead || stateManager == null || stateManager.IsIntroImmune)
            return;

        if (damageInfo.HasValue)
        {
            Barrier side = SimplifyVectorToDirection(damageInfo.Value.HitDirection);
            if (side != Barrier.None && stateManager.HasBarrier(side))
            {
                stateManager.DamageBarrier(side, amount);
                return;
            }
        }

        float previousHp = currentHp;
        currentHp = Mathf.Max(0f, currentHp - amount);
        if (previousHp > maxHp * 0.5f && currentHp <= maxHp * 0.5f && !secondPhaseStarted)
        {
            secondPhaseStarted = true;
            SecondPhaseStarted?.Invoke();
        }

        if (currentHp > 0f)
            return;

        isDead = true;
        if (TryGetComponent(out Animator animator))
            animator.SetTrigger("Death");

        stateManager.DisableControl();
        if (!TryGetComponent(out Animator _))
            CompleteDeath();
    }

    public new void Death()
    {
        if (isDead)
            CompleteDeath();
    }

    private void CompleteDeath()
    {
        RaiseDied();
        Destroy(gameObject);
    }

    private Barrier SimplifyVectorToDirection(Vector2 vector)
    {
        if (vector.sqrMagnitude <= 0.0001f)
            return Barrier.None;

        if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
            return vector.x < 0f ? Barrier.Left : Barrier.Right;

        return vector.y > 0f ? Barrier.Up : Barrier.Down;
    }
}
