using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/CoyoteTime", fileName = "PlayerState_CoyoteTime")]
public class PlayerState_CoyoteTime : PlayerState
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float coyoteTime = 0.1f;
    [SerializeField] AudioClip fallSFX;

    public override void Enter()
    {
        
        base.Enter();  // use Enterfunc
        player.SetUseGravity(0);
        
    }

    public override void Exit()
    {
        player.SetUseGravity(1);
    }

    public override void LogicUpdate()
    {
            

        if (input.Jump)
        {
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));

        }

        if (stateDurationTime > coyoteTime || !input.ifMove)  // when player isn't move or larger than coyoteTime
        {
            player.PlayerSFX.PlayOneShot(fallSFX);
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }

        

    }

    public override void PhysicUpdate()
    {
        player.Move(runSpeed);
    }
}
