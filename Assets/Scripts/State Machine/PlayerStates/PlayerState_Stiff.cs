using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Stiff", fileName = "PlayerState_Stiff")]
public class PlayerState_Stiff : PlayerState
{
    [SerializeField] float stiffTime = 0.1f;
    // Start is called before the first frame update
    public override void Enter()
    {
        base.Enter();
        currentSpeed = 0f;
    }

    // Update is called once per frame
    public override void LogicUpdate()
    {
        if (stateDurationTime > stiffTime && input.ifMove)  // when player isn't move or larger than coyoteTime
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        if (stateDurationTime > stiffTime && !input.ifMove)  // when player isn't move or larger than coyoteTime
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

    }
    public override void PhysicUpdate()
    {
        player.Move(currentSpeed);
    }

}
