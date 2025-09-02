using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerState : ScriptableObject, IState
{
    [SerializeField] string stateName;  // string2hash
    [SerializeField] float animeTransPer = 0f;   // anime trans percentage
    //

    float stateStartTime;

    int stateHash;

    protected float currentSpeed;  // player's current running speed

    protected Animator anim;
    protected PlayerController player;
    protected PlayerStateMachine stateMachine;
    protected PlayerInput input;

    protected bool isAnimationFinished => stateDurationTime >=   // check if anime play finished
                                   anim.GetCurrentAnimatorStateInfo(0).length;
                                                                // cal anime play time
    protected float stateDurationTime => Time.time - stateStartTime;  
   

    public void Initialize(Animator anim, PlayerController player, PlayerInput input, 
        PlayerStateMachine stateMachine)
    {

        this.input = input;
        this.player = player;
        this.anim = anim;
        this.stateMachine = stateMachine;
    }

    private void OnEnable()
    {
        stateHash = Animator.StringToHash(stateName);
    }

    public virtual void Enter()   // add virtual to be rewrite in children
    {
        anim.CrossFade(stateHash, animeTransPer);  
                        // every time children play anime, can just use Enter func
        stateStartTime = Time.time;  // record anime start time
        //Debug.Log("[Now in :" + stateName + "]");
    }

    public virtual void Exit()
    {
       
    }

    public virtual void LogicUpdate()
    {
        
    }

    public virtual void PhysicUpdate()
    {
        
    }
}
