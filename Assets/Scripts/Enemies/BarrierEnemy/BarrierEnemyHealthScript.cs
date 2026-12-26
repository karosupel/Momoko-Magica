using System.Collections.Generic;
using UnityEngine;

public class BarrierEnemyHealthScript : EnemyHealthScript
{
    private float barrierMaxHp;

    private readonly Dictionary<Barrier, float> barrierHp = new Dictionary<Barrier, float>();
    private BarrierEnemyStateManager barrierStateManager;

    protected new void Start()
    {
        base.Start();
        barrierStateManager = GetComponent<BarrierEnemyStateManager>();
        if (barrierStateManager == null)
            Debug.LogError("BarrierEnemyHealthScript requires a BarrierEnemyStateManager.", this);

        if (barrierStateManager.enemyStats is BarrierEnemyStats stats)
            barrierMaxHp = stats.barrierMaxHp;
        else
            Debug.LogError("BarrierEnemyHealthScript requires BarrierEnemyStats.", this);
    }

    public override void GetHit(float amount, DamageInfo? damageInfo = null)
    {
        if (!TryGetComponent(out EnemyStateManager enemyState) ||
            !enemyState.HasPassedEnemyTrigger)
        {
            return;
        }

        if (damageInfo.HasValue && barrierStateManager != null)
        {
            Barrier side = SimplifyVectorToDirection(damageInfo.Value.HitDirection);
            if (side != Barrier.None && barrierStateManager.HasBarrier(side))
            {
                if (!barrierHp.TryGetValue(side, out float currentBarrierHp))
                    currentBarrierHp = barrierMaxHp;

                currentBarrierHp -= amount;
                if (currentBarrierHp <= 0f)
                {
                    barrierStateManager.RemoveBarrier(side);
                    barrierHp.Remove(side);
                    Debug.Log(gameObject.name + " " + side + " barrier destroyed.");
                }
                else
                {
                    barrierHp[side] = currentBarrierHp;
                    Debug.Log(gameObject.name + " " + side + " barrier HP: " + currentBarrierHp);
                }

                return;
            }
        }

        base.GetHit(amount, damageInfo);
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
