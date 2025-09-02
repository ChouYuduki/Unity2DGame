using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName ="Data/StateMachine/PlayerState/Run",fileName ="PlayerState_Run" )]
public class PlayerState_Run : PlayerState
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float accel = 5f;
    [SerializeField] AudioClip runSFX;
    public GameObject attackBox;

    public override void Enter()
    {
        
        base.Enter();  // use Enterfunc
        currentSpeed = player.playerMoveSpeed;   // set currentspeed
        player.PlayerSFX.Play();

        
    }

    public override void Exit()
    {
        player.PlayerSFX.Stop();

    }

    public override void LogicUpdate()
    {
        if(!input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

        if (input.Jump)
        {
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));

        }
        if(input.Dash)
        {
            player.ifDash = true;
            stateMachine.SwitchState(typeof(PlayerState_Dash));
        }

        if (!player.isGrounded)  // when player run and fall from platform
        {
            stateMachine.SwitchState(typeof(PlayerState_CoyoteTime));
        }

        if(input.Attack && player.canAttack)
        {
            stateMachine.SwitchState(typeof(PlayerState_Attack1));
        }

        if(player.isHurt == true)
        {
            stateMachine.SwitchState(typeof(PlayerState_Hurt));
        }
        currentSpeed = Mathf.MoveTowards(currentSpeed, runSpeed, accel * Time.deltaTime);  // record current speed and smooth
        //currentSpeed = runSpeed;


    }

    public override void PhysicUpdate()
    {
        player.Move(currentSpeed);
        

    }   


}
