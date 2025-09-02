using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Attack4", fileName = "PlayerState_Attack4")]

public class PlayerState_Attack4 : PlayerState
{
    public float stiffTime = 0.15f;

    //protected bool ifBackAttack => this.stateDurationTime > backAttackTime;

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

        else if (input.Attack && stateDurationTime > stiffTime)
        {
            stateMachine.SwitchState(typeof(PlayerState_Attack5));
        }

    }
}
