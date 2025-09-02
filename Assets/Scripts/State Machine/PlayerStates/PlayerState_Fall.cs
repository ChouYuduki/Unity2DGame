using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Fall", fileName = "PlayerState_Fall")]


public class PlayerState_Fall : PlayerState
{
    [SerializeField] AnimationCurve fallSpeedCurve;
    [SerializeField] float moveSpeedInAir = 5f;
    //[SerializeField] AudioClip fallSFX;



    public override void LogicUpdate()
    {
        if (player.isGrounded)
        {
            stateMachine.SwitchState(typeof(PlayerState_Land));
            // Debug.Log("has been landed");
        }

        if (player.isHurt == true)
        {
            stateMachine.SwitchState(typeof(PlayerState_Hurt));
        }

        if (input.Jump)
        {

            if (player.canAirJump)
            {
                stateMachine.SwitchState(typeof(PlayerState_AirJump));
                return;
            }

            input.SetJumpInputBufferTimer();
        }

    }

    public override void PhysicUpdate()
    {
        player.Move(moveSpeedInAir);
        // rewrite fall physics
        player.SetVelocityY(fallSpeedCurve.Evaluate(stateDurationTime));
    }
}
