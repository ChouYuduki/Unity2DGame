using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] float jumpInputBufferTime = 0.5f;  // Buffer time max
    WaitForSeconds waitJumpInputBufferTime;

    PlayerInputActions playerInputActions;

    Vector2 _axes => playerInputActions.GamePlay.Axes.ReadValue<Vector2>();

    public bool HasJumpInputBuffer { get; set; }
    public bool Attack => playerInputActions.GamePlay.Attack.WasPressedThisFrame();
    public bool Jump => playerInputActions.GamePlay.Jump.WasPressedThisFrame();
    public bool StopJump => playerInputActions.GamePlay.Jump.WasReleasedThisFrame();
    public bool Dash => playerInputActions.GamePlay.Dash.WasPressedThisFrame();
    public bool Check => playerInputActions.GamePlay.Check.WasPressedThisFrame();
    public bool ifMove => AxisX != 0f;
    public float AxisX => _axes.x;
    public bool Pause => playerInputActions.GamePlay.Pause.WasPressedThisFrame();
    public bool OpenBag => playerInputActions.GamePlay.Bag.WasPressedThisFrame();
    public bool Unpause => playerInputActions.PauseMenu.Unpause.WasPressedThisFrame();
    public bool CloseBag => playerInputActions.PauseMenu.UnBag.WasPressedThisFrame();


    private void Awake()
    {
        playerInputActions = new PlayerInputActions();

        waitJumpInputBufferTime = new WaitForSeconds(jumpInputBufferTime);
    }

    private void OnEnable()
    {
        playerInputActions.GamePlay.Jump.canceled += delegate
        {
            HasJumpInputBuffer = false;
        };
    }

    /*
    private void OnGUI()     // for Debug directly into game 
    {
        Rect rect = new Rect(200, 200, 200, 200);
        string message = "Has Jump Input Buffer: " + HasJumpInputBuffer;
        GUIStyle style = new GUIStyle();

        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        GUI.Label(rect, message, style);
    }
    */

    //---------------------------Input Part---------------------------
    public void EnableGameplayInputs()
    {
        SwitchActionMap(playerInputActions.GamePlay, false);
    }

    public void EnablePauseMenuInput()
    {
        SwitchActionMap(playerInputActions.PauseMenu, true);
    }

    // display all of input, when pick up items, etc
    public void DisableAllInput()
    {
        playerInputActions.Disable();

    }

    public void SetJumpInputBufferTimer()   // in case that Coroutine start repeatly
    {
        StopCoroutine(nameof(JumpInputBufferCoroutine));
        StartCoroutine(nameof(JumpInputBufferCoroutine));
    }

    void SwitchActionMap(InputActionMap actionMap, bool isUIInput) // switchActionMap, 2nd para is check mouse
    {
        playerInputActions.Disable();
        actionMap.Enable();

        if (isUIInput)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    public void SwitchToDynamicUpdateMode()
    {
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
    }
    public void SwitchToFixedUpdateMode()
    {
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInFixedUpdate;
    }


    IEnumerator JumpInputBufferCoroutine()
    {
        HasJumpInputBuffer = true;
        yield return waitJumpInputBufferTime;
        HasJumpInputBuffer = false;

    }


}

