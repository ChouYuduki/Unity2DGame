using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


[CreateAssetMenu(menuName ="Data/StateMachine/PlayerState/Idle", fileName ="PlayerState_Idle")]

public class PlayerState_Idle : PlayerState
{
    [SerializeField] public OpenDoor door;

    // [SerializeField] float decel = 20f;
    [SerializeField] AudioClip fallSFX;
    public override void Enter()
    {
        //anim.Play("R_Wait");
        base.Enter();

        currentSpeed = player.playerMoveSpeed;

        door = FindObjectOfType<OpenDoor>();


        //player.SetVelocityX(0f);
    }

    public override void LogicUpdate()
    {
        if(input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        if (input.Dash)
        {
            player.ifDash = true;
            stateMachine.SwitchState(typeof(PlayerState_Dash));
        }

        if (input.Jump)
        {
            Debug.Log("jumpup1");
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));

        }

        if (!player.isGrounded)  // when player stop run and slip falling from platform
        {
            player.PlayerSFX.PlayOneShot(fallSFX);
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }

        if (input.Attack && player.canAttack)
        {
            stateMachine.SwitchState(typeof(PlayerState_Attack1));
        }

        if (player.isHurt == true)
        {
            stateMachine.SwitchState(typeof(PlayerState_Hurt));
        }

        //if (input.Check && door.IsDoorOpen())
        //{
        //    SceneLoader.instance.LoadStartScene();
        //    //UnityEngine.SceneManagement.SceneManager.LoadScene(door.Scene_index);
        //}

        //currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, decel * Time.deltaTime);
        currentSpeed = 0;
    }

    public override void PhysicUpdate()
    {
         player.SetVelocityX(currentSpeed);  // set current speed and player's toward
    }


}
