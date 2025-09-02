using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Land", fileName = "PlayerState_Land")]

public class PlayerState_Land : PlayerState
{
    [SerializeField] float stiffTime = 0.2f;  // when land stiff for a litte time 
    [SerializeField] AudioClip landSFX;

    public override void Enter()
    {
        base.Enter();

        player.Setvelocity(Vector3.zero);
        player.canAirJump = true;  // can air jump again
        player.PlayerSFX.Stop();
        player.PlayerSFX.PlayOneShot(landSFX);
    }

    public override void LogicUpdate()
    {
        if (input.HasJumpInputBuffer || input.Jump)  // wider jump detect
        {
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));
        }

        if(stateDurationTime < stiffTime)
        {
            return;   // stiff for a while
        }

        if (input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        if(isAnimationFinished)
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

    }
}
