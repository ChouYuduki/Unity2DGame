using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateMachine  // it will be mount onto player obj
{
    [SerializeField]
    PlayerState[] states;
    Animator _anim;
    PlayerInput _input;
    PlayerController _player;
    

    private void Awake()
    {
        _anim = GetComponentInChildren<Animator>();
        _input = GetComponent<PlayerInput>();
        _player = GetComponent<PlayerController>();
        

        stateTable = new Dictionary<System.Type, IState>(states.Length);

        foreach(PlayerState state in states)
        {
           state.Initialize(_anim, _player, _input, this);
           
            stateTable.Add(state.GetType(), state);
        }

        // Do player states initialization here
    }

    private void Start()
    {
        SwitchOn(stateTable[typeof(PlayerState_Idle)]);
    }
}
