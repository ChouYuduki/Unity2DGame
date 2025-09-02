using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/AirJump", fileName = "PlayerState_AirJump")]

public class PlayerState_AirJump : PlayerState
{
    [SerializeField] float jumpForce = 8f;  // related to the height of jump
    [SerializeField] float moveSpeedInAir = 5f;
    [SerializeField] AudioClip jumpSFX;
    [SerializeField] AudioClip fallSFX;

    //[SerializeField] ParticleSystem jumpVFX;


    public override void Enter()
    {
        base.Enter();

        player.canAirJump = false;

        player.SetVelocityY(jumpForce);

        player.PlayerSFX.PlayOneShot(jumpSFX);
       

    }

    public override void LogicUpdate()
    {
        if ( player.isFalling)    // if not hold jump press, then start falling
        {

            player.PlayerSFX.PlayOneShot(fallSFX);
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }

        
        if (input.Dash)
        {
            player.ifDash = true;
            stateMachine.SwitchState(typeof(PlayerState_Dash));
        }
    }

    public override void PhysicUpdate()
    {
        player.Move(moveSpeedInAir);
    }
}
