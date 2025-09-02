using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Dash", fileName = "PlayerState_Dash")]
public class PlayerState_Dash : PlayerState
{
    //[SerializeField] float dashSpeed = 9f;
    ////[SerializeField] float accel = 5f;
    //[SerializeField, Range(0f, 1.0f)] float dashTime = 1.0f;    
    public float DashDistance;
    public float DashSpeed;

    [SerializeField] AudioClip fallSFX;


    public override void Enter()
    {

        base.Enter();  // use Enterfunc
        //currentSpeed = dashSpeed;   // set currentspeed
        //player.PlayerSFX.Play();
        currentSpeed = 0f;
        var targetPos = new Vector3(player.transform.position.x + DashDistance * player.transform.localScale.x,
                                        player.transform.position.y);
        
        player.DashMove(targetPos, DashSpeed);

    }

    public override void Exit()
    {
        //player.PlayerSFX.Stop();
        
        currentSpeed = 0f;
        
    }

    public override void LogicUpdate()
    {
        //if (stateDurationTime > dashTime)  // when player isn't move or larger than coyoteTime
        //{
        //    //player.PlayerSFX.PlayOneShot(fallSFX);
        //    stateMachine.SwitchState(typeof(PlayerState_Stiff));
        //}
        
        if(player.ifDash == false)
        {
            
            stateMachine.SwitchState(typeof(PlayerState_Stiff));
        }
    }

    public override void PhysicUpdate()
    {
        //Debug.Log(player._rigidBody.velocity.x);
        //player.DashMove(dashSpeed);
        ShadowPool.instance.GetFormPool();
        
    }



}