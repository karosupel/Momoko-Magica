using UnityEngine;

public class PlayerStunnedState : PlayerBaseState
{
    public PlayerBaseState previousState;
    public float stunDuration;
    private float stunTimer = 0f;

    public bool isStunned;
    public override void EnterState(PlayerStateManager player)
    {
        stunTimer = 0f;
        isStunned = true;
        Debug.Log("player stunned");
    }

    public override void UpdateState(PlayerStateManager player)
    {
        stunTimer += Time.deltaTime;
        if(stunTimer >= stunDuration)
        {
            isStunned = false;
            player.SwitchState(previousState);
        }
    }
}
