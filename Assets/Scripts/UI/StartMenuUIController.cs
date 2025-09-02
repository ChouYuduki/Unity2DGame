using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuUIController : Singleton<StartMenuUIController>
{
    //public GameObject inGameUI;

    [SerializeField] PlayerInput playerInput;

    [SerializeField] Button startButton;
    [SerializeField] Button continueButton;
    [SerializeField] Button exitButton;

    public SceneLoadEventSO loadEventSO;
    public GameSceneSO scene2go;
    public FadeEventSO fadeEventSO;
    public Vector3 pos2go;

    private void Start()
    {
        WhenEnterGame();

        
    }
    private void OnEnable()
    {   

        startButton.onClick.AddListener(OnStartButtonClick);
        continueButton.onClick.AddListener(OnContinueButtonClick);
        exitButton.onClick.AddListener(OnExitButtonClick);
        
    }

    private void OnDisable()
    {
        
        startButton.onClick.RemoveAllListeners();
        continueButton.onClick.RemoveAllListeners();
        exitButton.onClick.RemoveAllListeners();

    }

    private void FixedUpdate()
    {
        playerInput.EnablePauseMenuInput();
    }

    void OnStartButtonClick()
    {
        
        WhenOperatePlayer();
        loadEventSO.StartLoadRequestEvent(scene2go, pos2go, true);
        //inGameUI.SetActive(true);
    }

    void OnContinueButtonClick()
    {
        WhenOperatePlayer();
        Debug.Log("Continue");
    }

    void OnExitButtonClick()
    {
        Debug.Log("Exit");
    }

    void WhenEnterGame()
    {
        Time.timeScale = 0f;
        Debug.Log("Now enter");
        playerInput.DisableAllInput();
        
        //playerInput.SwitchToDynamicUpdateMode();
    }

    void WhenOperatePlayer()
    {
        this.gameObject.SetActive(false);
        Time.timeScale = 1f;
        playerInput.EnableGameplayInputs();
    }

}
