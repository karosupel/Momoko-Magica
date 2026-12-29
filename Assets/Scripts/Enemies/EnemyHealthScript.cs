using UnityEngine;
using System;

public class EnemyHealthScript : HealthScript
{
    private bool isDead;

    protected new void Start()
    {
        base.Start();
    }
    // EnemyHealthScript
    public event Action Died;

    public override void GetHit(float amount, DamageInfo? damageInfo = null)
    {
        if (isDead)
            return;

        if (!TryGetComponent(out EnemyStateManager enemyState) ||
            !enemyState.HasPassedEnemyTrigger)
        {
            return;
        }

        currentHp -= amount;
        Debug.Log(gameObject.name + "current hp = " + currentHp.ToString());
        if (currentHp > 0f)
            return;

        currentHp = 0f;
        isDead = true;

        if (TryGetComponent(out Animator animator))
        {
            animator.SetTrigger("Death");
        }

        if (TryGetComponent(out EnemyStateManager enemyStateControl))
        {
            enemyStateControl.DisableControl();
        }

        if (!TryGetComponent(out Animator _))
        {
            CompleteDeath();
        }
    }

    // Called by the death animation's Animation Event.
    public void Death()
    {
        if (!isDead)
            return;

        CompleteDeath();
    }

    private void CompleteDeath()
    {
        RaiseDied();
        Destroy(gameObject);
    }

    protected void RaiseDied()
    {
        Died?.Invoke();
    }
}
