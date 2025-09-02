using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Attack5", fileName = "PlayerState_Attack5")]

public class PlayerState_Attack5 : PlayerState
{
    [SerializeField] float backAttackTime = 2f;
    protected bool ifBackAttack => stateDurationTime > backAttackTime;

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

        //else if (isAnimationFinished && input.Attack && !ifBackAttack)
        //{
        //    stateMachine.SwitchState(typeof(PlayerState_Attack4));
        //}

    }
}
