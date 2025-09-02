using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    IState currentState;
    protected Dictionary<System.Type, IState> stateTable;

    void Update()
    {
        currentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        currentState.PhysicUpdate();
    }

    protected void SwitchOn(IState newState)  // it will be called in its children class(so use protected)
    {
        currentState = newState;
        currentState.Enter();
    }

    public void SwitchState(IState newState)   // a public func to switch into a new state
    {
        currentState.Exit();
        SwitchOn(newState);
    }

    public void SwitchState(System.Type newStateType)   // a public func to switch into a new state
    {
        SwitchState(stateTable[newStateType]);
    }
}
