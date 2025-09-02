using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Attack1", fileName = "PlayerState_Attack1")]

public class PlayerState_Attack1 : PlayerState
{
    public float stiffTime = 0.01f;
    [SerializeField] AudioClip attackSFX;
    

    //[Header("AttackBoxData")]
    //public float damage;
    //public Vector2 attackOffset;
    //public Vector2 attackSize;
    //public LayerMask attackableLayer;
    
    //ContactFilter2D _attackFilter;
    //Collider2D[] _attackableResults = new Collider2D[8];

    

    public override void Enter()
    {
        base.Enter();
        player.SetVelocityX(0);
        player.PlayerSFX.PlayOneShot(attackSFX);
        Debug.Log("Attack1"+ this.stateDurationTime);

        
        //// set collider fliter that can be collide in special layer/collider
        //_attackFilter.layerMask = attackableLayer;
        //_attackFilter.useLayerMask = true;
        //_attackFilter.useTriggers = false;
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

        else if(isAnimationFinished && input.ifMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Run));
        }

        else if(input.Attack && stateDurationTime > stiffTime)
        {
            stateMachine.SwitchState(typeof(PlayerState_Attack2));
        }

    }



}
