using System;
using UnityEngine;

public class EnemyStateManager : MonoBehaviour
{
    public const float AttackConeHalfAngle = 30f;

    [SerializeField] protected Animator animator;

    [SerializeField] private EnemyStatistics baseEnemyStats;
    public virtual EnemyStatistics enemyStats => baseEnemyStats;
    EnemyBaseState currentState;
    public EnemyMoveState moveState = new EnemyMoveState();
    public virtual EnemyBaseState AttackState { get; } = new EnemyAttackState();
    public EnemyStunnedState stunnedState = new EnemyStunnedState();

    [Header("Movement Parameters")]
    [SerializeField] float speed;
    [SerializeField] float frequency;
    [SerializeField] float magnitude;
    [SerializeField] float enemyStopDistance = 0.5f; 
    public Vector2 direction = Vector2.down;

    [Header("Attack Parameters")]
    [SerializeField] float attackRange;
    [SerializeField] float damage;
    [SerializeField] float damageTimeInterval;
    [SerializeField] float stunDuration;
    private bool hasPassedEnemyTrigger;

    public bool HasPassedEnemyTrigger => hasPassedEnemyTrigger;

    //getters & setters
    public EnemyBaseState CurrentState {get {return currentState;} set{currentState = value;}}
    public float Speed {get {return speed;} set{speed = value;}}
    public float Frequency {get {return frequency;} set{frequency = value;}}
    public float Magnitude {get {return magnitude;} set{magnitude = value;}}
    public float EnemyStopDistance {get {return enemyStopDistance;} set{enemyStopDistance = value;}}
    public float AttackRange {get {return attackRange;} set{attackRange = value;}}
    public float Damage {get {return damage;} set{damage = value;}}
    public float DamageTimeInterval {get {return damageTimeInterval;} set {damageTimeInterval = value;}}

    public float StunDuration {get {return stunDuration;} set {stunDuration = value;}}
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        if (enemyStats == null)
        {
            Debug.LogError($"{GetType().Name} requires enemy statistics.", this);
            return;
        }

        speed = enemyStats.speed;
        frequency = enemyStats.frequency;
        magnitude = enemyStats.magnitude;
        enemyStopDistance = enemyStats.enemyStopDistance;
        attackRange = enemyStats.attackRange;
        damage = enemyStats.damage;
        damageTimeInterval = enemyStats.damageTimeInterval;
        stunDuration = enemyStats.stunDuration;

        currentState = moveState;
        UpdateAnimationParameters(moveState);
        currentState.EnterState(this);
        
    }

    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this);
    }

    void FixedUpdate()
    {
        currentState.FixedUpdateState(this);
    }

    public void SwitchState(EnemyBaseState state)
    {
        currentState = state;
        SetAnimatorBool("isMoving", state == moveState);
        SetAnimatorBool("isAttacking", state == AttackState);
        SetAnimatorBool("isStunned", state == stunnedState);
        UpdateAnimationParameters(state);
        currentState.EnterState(this);
    }

    protected virtual void UpdateAnimationParameters(EnemyBaseState state)
    {
    }

    protected void SetAnimatorBool(string parameterName, bool value)
    {
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == parameterName)
            {
                animator.SetBool(parameterName, value);
                return;
            }
        }
    }

    public void Stun(float duration)
    {
        stunnedState.previousState = currentState;
        stunnedState.stunDuration = duration;
        SwitchState(stunnedState);
    }

    // Called by the attack animation's Animation Event.
    public void Attack()
    {
        if (enabled && currentState != null)
            currentState.OnAttack(this);
    }

    public void DisableControl()
    {
        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (TryGetComponent(out Collider2D collider))
            collider.enabled = false;

        if (TryGetComponent(out ShootingScript shootingScript))
            shootingScript.enabled = false;

        enabled = false;
    }

    public virtual void SetHasPassedEnemyTrigger(bool value)
    {
        hasPassedEnemyTrigger = value;
        UpdateAnimationParameters(CurrentState);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ShootTrigger"))
            SetHasPassedEnemyTrigger(true);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 rayDirection = ((Vector3)direction).normalized;
        Gizmos.DrawLine(transform.position, transform.position + rayDirection * attackRange);
        Gizmos.DrawLine(transform.position, transform.position + Quaternion.AngleAxis(AttackConeHalfAngle, Vector3.forward) * rayDirection * attackRange);
        Gizmos.DrawLine(transform.position, transform.position + Quaternion.AngleAxis(-AttackConeHalfAngle, Vector3.forward) * rayDirection * attackRange);
    }
}
