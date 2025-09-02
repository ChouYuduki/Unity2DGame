using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Hurt", fileName = "PlayerState_Hurt")]

public class PlayerState_Hurt : PlayerState
{
    [SerializeField] float hurtTime = 1f;

    public override void Enter()
    {
        base.Enter();
        player.PlayerSFX.Stop();
        // hurtSFX
        player.SetVelocityX(-2.5f * player.transform.localScale.x);
        player.SetVelocityY(2.0f);
        CameraShakeManager.instance.CameraShake(player.impulseSource);
        //Debug.Log("hurt!!");
    }

    public override void Exit()
    {
        player.isHurt = false;
    }

    public override void LogicUpdate()
    {
        if (stateDurationTime > hurtTime && input.ifMove)  // when player isn't move or larger than coyoteTime
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        if (stateDurationTime > hurtTime && !input.ifMove)  // when player isn't move or larger than coyoteTime
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

    }

    public override void PhysicUpdate()
    {

    }

}
