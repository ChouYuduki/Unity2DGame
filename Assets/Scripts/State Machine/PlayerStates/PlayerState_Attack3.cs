using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Attack3", fileName = "PlayerState_Attack3")]

public class PlayerState_Attack3 : PlayerState
{
    public float stiffTime = 0.15f;


    public override void Enter()
    {
        base.Enter();
        player.SetVelocityX(0);
    }

    public override void LogicUpdate()
    {
        //if (input.Attack)
        //{
        //    stateMachine.SwitchState(typeof(PlayerState_Attack2));
        //}

        if (isAnimationFinished && !input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

        else if (isAnimationFinished && input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        else if (input.Attack && stateDurationTime > stiffTime )
        {
            stateMachine.SwitchState(typeof(PlayerState_Attack4));
        }

    }
}
