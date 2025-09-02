using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/JumpUp", fileName = "PlayerState_JumpUp")]

public class PlayerState_JumpUp : PlayerState
{
    [SerializeField] float jumpForce = 8f;  // related to the height of jump
    [SerializeField] float moveSpeedInAir = 5f;
    // [SerializeField] ParticleSystem jumpVFX;
    [SerializeField] AudioClip jumpSFX;
    [SerializeField] AudioClip fallSFX;


    public override void Enter()
    {
        base.Enter();
        
        input.HasJumpInputBuffer = false;  // close jump buffer

        player.SetVelocityY(jumpForce);

        player.PlayerSFX.PlayOneShot(jumpSFX);

        //Instantiate(jumpVFX, player.transform.position, Quaternion.identity);
            
        
    }

    public override void LogicUpdate()
    {
        
        if (player.isFalling)    // if not hold jump press, then start falling
        {
            player.PlayerSFX.PlayOneShot(fallSFX);
            stateMachine.SwitchState(typeof(PlayerState_Fall));
            //jumpVFX.Play();
        }

        //if(player.isGrounded && !input.Jump)
        //{
        //    stateMachine.SwitchState(typeof(PlayerState_Land));
        //}
        if (input.Dash)
        {
            player.ifDash = true;
            stateMachine.SwitchState(typeof(PlayerState_Dash));
        }

        if (input.Jump)
        {
            //jumpVFX.Play();
            if (player.canAirJump)
            {
                Debug.Log("jumpup2");
                stateMachine.SwitchState(typeof(PlayerState_AirJump));
                
            }
        }
    }

    public override void PhysicUpdate()
    {
        player.Move(moveSpeedInAir);
        //jumpVFX.Play();
    }
}
