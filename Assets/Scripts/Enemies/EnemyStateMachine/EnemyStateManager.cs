using UnityEngine;

public class EnemyStateManager : MonoBehaviour
{
    EnemyBaseState currentState;
    public EnemyMoveState moveState = new EnemyMoveState();
    public EnemyAttackState attackState = new EnemyAttackState();

    [Header("Movement Parameters")]
    [SerializeField] float speed;
    [SerializeField] float frequency;
    [SerializeField] float magnitude;
    [SerializeField] float attackRange;
    public Vector2 direction = Vector2.down;


    //getters & setters
    public float Speed {get {return speed;} set{speed = value;}}
    public float Frequency {get {return frequency;} set{frequency = value;}}
    public float Magnitude {get {return magnitude;} set{magnitude = value;}}
    public float AttackRange {get {return attackRange;} set{attackRange = value;}}
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState = moveState;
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
        currentState.EnterState(this);
    }
}
