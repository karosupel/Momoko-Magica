using UnityEngine;
using System;

public class EnemyHealthScript : HealthScript
{
    protected new void Start()
    {
        base.Start();
    }
    // EnemyHealthScript
    public event Action Died;
    private bool isDead;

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
        Died?.Invoke();
        Destroy(gameObject);
    }
}
