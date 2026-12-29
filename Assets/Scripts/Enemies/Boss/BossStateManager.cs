using UnityEngine;

public class BossStateManager : MonoBehaviour
{
    BossBaseState currentState;
    BossMoveState bossMove = new BossMoveState();
    BossFirstPhase bossFirstPhase = new BossFirstPhase();
    BossSecondPhase bossSecondPhase = new BossSecondPhase();

    [Header("Barriers")]
    [SerializeField] Barrier barrier_placements;

    [Header("Move State Parameters")]
    public float yToStop = 0f; //na którym y ma sie zatrzymać i zacząć atakować
    public float yToPlayEnterAnimation = 2f;
    public float speed = 1f;
    public float frequency = 6f;

    [Header("First Phase")]

    public GameObject projectilePrefab;
    public int amountOfSmallProjectiles;
    public float speedOfSmallProjectiles;

    [Header("Second Phase")]
    public int holeSize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected new void Start()
    {
        currentState = bossMove;
        currentState.EnterState(this);
    }

    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this);
    }

    public new void SwitchState(BossBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }
}
