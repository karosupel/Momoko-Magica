using UnityEngine;

public abstract class EnemyBaseState
{
    protected RaycastHit2D RaycastAttackCone(Vector3 startPoint, Vector2 direction, float range, LayerMask layer)
    {
        Vector2 rayDirection = direction.normalized;
        Vector2 rightDirection = (Vector2)(Quaternion.AngleAxis(EnemyStateManager.AttackConeHalfAngle, Vector3.forward) * (Vector3)rayDirection);
        Vector2 leftDirection = (Vector2)(Quaternion.AngleAxis(-EnemyStateManager.AttackConeHalfAngle, Vector3.forward) * (Vector3)rayDirection);

        RaycastHit2D hit = Physics2D.Raycast(startPoint, rayDirection, range, layer);
        if (hit.collider != null)
            return hit;

        hit = Physics2D.Raycast(startPoint, rightDirection, range, layer);
        if (hit.collider != null)
            return hit;

        return Physics2D.Raycast(startPoint, leftDirection, range, layer);
    }

    public abstract void EnterState(EnemyStateManager enemy);
    public abstract void UpdateState(EnemyStateManager enemy);
    public abstract void FixedUpdateState(EnemyStateManager enemy);

    public virtual void OnAttack(EnemyStateManager enemy)
    {
    }
}
