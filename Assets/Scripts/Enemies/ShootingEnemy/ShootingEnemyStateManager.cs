using UnityEngine;

public class ShootingEnemyStateManager : EnemyStateManager
{
    [SerializeField] private ShootingEnemyStats shootingEnemyStats;
    public override EnemyStatistics enemyStats => shootingEnemyStats;
    private ShootingScript shootingScript;
    private bool isTopStacked;
    public override EnemyBaseState AttackState { get; } = new ShootingEnemyAttackState();
    public bool IsTopStacked => isTopStacked;

    protected override void Start()
    {
        base.Start();

        shootingScript = GetComponent<ShootingScript>();
        if (shootingScript == null)
        {
            Debug.LogError("ShootingEnemyStateManager requires a ShootingScript.", this);
            return;
        }

        shootingScript.Configure(shootingEnemyStats);
        UpdateShootingAnimation();
    }

    public void StartShooting()
    {
        shootingScript.enabled = true;
    }

    public void StopShooting()
    {
        shootingScript.enabled = false;
    }

    public void SetTopStacked(bool value)
    {
        isTopStacked = value;
        UpdateShootingAnimation();

        if (isTopStacked)
        {
            if (TryGetComponent(out Rigidbody2D rb))
                rb.linearVelocity = Vector2.zero;

            SwitchState(AttackState);
        }
    }

    public override void SetHasPassedEnemyTrigger(bool value)
    {
        base.SetHasPassedEnemyTrigger(value);
        UpdateShootingAnimation();
    }

    protected override void UpdateAnimationParameters(EnemyBaseState state)
    {
        UpdateShootingAnimation(state);
    }

    private void UpdateShootingAnimation()
    {
        UpdateShootingAnimation(CurrentState);
    }

    private void UpdateShootingAnimation(EnemyBaseState state)
    {
        if (animator == null)
            return;

        bool isMoving = state == moveState && !isTopStacked;
        bool isShooting = isTopStacked || HasPassedEnemyTrigger;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isShooting", isShooting);
        animator.SetBool("isTop", isTopStacked);
    }
}
