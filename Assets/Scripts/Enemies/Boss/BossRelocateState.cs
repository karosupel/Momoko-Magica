using UnityEngine;

public class BossRelocateState : BossBaseState
{
    private Rigidbody2D rb;
    private Collider2D hitbox;
    private Vector2 relocationPoint;
    private Collider2D range;
    private float offset;

    public override void EnterState(BossStateManager enemy)
    {
        rb = enemy.rb;
        hitbox = enemy.hitbox;
        hitbox.enabled = false;
        range = WaveManagerScript.Instance.walls.transform.GetChild(3).GetComponent<BoxCollider2D>();
        offset = enemy.offset;

        if (rb == null)
        {
            Debug.LogError("BossRelocateState requires Rigidbody2D.", enemy);
            enemy.SwitchState(enemy.currentAttackPhase);
            return;
        }

        if (range == null)
        {
            Debug.LogError("BossRelocateState requires relocation range.", enemy);
            enemy.SwitchState(enemy.currentAttackPhase);
            return;
        }

        relocationPoint = PickRelocationPoint(enemy.transform.position);
        enemy.IsIntroImmune = true;
        rb.linearVelocity = Vector2.zero;
    }

    public override void FixedUpdateState(BossStateManager enemy)
    {
        Vector2 direction = relocationPoint - (Vector2)enemy.transform.position;

        if (direction.magnitude <= 0.05f)
        {
            rb.linearVelocity = Vector2.zero;
            enemy.IsIntroImmune = false;
            if (enemy.animator != null)
                enemy.animator.SetBool("isRelocating", false);

            hitbox.enabled = true;
            enemy.SwitchState(enemy.currentAttackPhase);
            return;
        }

        rb.linearVelocity = direction.normalized * enemy.speed;
    }

    private Vector2 PickRelocationPoint(Vector2 currentPosition)
    {
        Vector2 leftCorner = range.bounds.min + new Vector3(offset, offset, 0f);
        Vector2 rightCorner = range.bounds.max - new Vector3(offset, offset, 0f);

        if (leftCorner.x > rightCorner.x || leftCorner.y > rightCorner.y)
        {
            Debug.LogError("Relocation offset is larger than the range.", range);
            return currentPosition;
        }

        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector2 candidate = new Vector2(
                Random.Range(leftCorner.x, rightCorner.x),
                Random.Range(leftCorner.y, rightCorner.y));

            if ((candidate - currentPosition).sqrMagnitude > 0.25f)
                return candidate;
        }

        return new Vector2(
            Random.Range(leftCorner.x, rightCorner.x),
            Random.Range(leftCorner.y, rightCorner.y));
    }

    public override void UpdateState(BossStateManager enemy)
    {
        
    }
}
