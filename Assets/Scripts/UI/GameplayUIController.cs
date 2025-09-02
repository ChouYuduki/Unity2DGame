using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUIController : MonoBehaviour
{
    [Header("==== PLAYER INPUT ====")]
    [SerializeField] PlayerInput playerInput;
    [Header("==== CANVAS ====")]
    [SerializeField] Canvas HPCanvas;
    [SerializeField] Canvas MapCanvas;
    [SerializeField] Canvas menusCanvas;
    [SerializeField] GameObject myBag;
    [SerializeField] GameObject startmenu;
    [SerializeField] GameObject optionPanel;
    [Header("==== BUTTON ====")]
    [SerializeField] Button resumeButton;
    [SerializeField] Button optionButton;
    [SerializeField] Button mainMenuButton;
    // Start is called before the first frame update
    
    public SceneLoadEventSO loadEventSO;
    public GameSceneSO scene2go;
    public Vector3 pos2go;


    private void Update()
    {
        if (playerInput.Pause)  
        {
            Pause();
        }

        if (playerInput.OpenBag)
        {
            OpenBag();
        }

        if(playerInput.Unpause)
        {
            Unpause();
        }
        if(playerInput.CloseBag)
        {
            CloseBag();
        }
    }

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(OnResumeButtonClick);
        optionButton.onClick.AddListener(OnOptionsButtonClick);
        mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
        
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveAllListeners();
        optionButton.onClick.RemoveAllListeners();
        mainMenuButton.onClick.RemoveAllListeners();
    }

    void Pause()
    {
        Debug.Log("Pause");
        Time.timeScale = 0f;
        HPCanvas.enabled = false;
        MapCanvas.enabled = false;
        menusCanvas.enabled = true;
        playerInput.EnablePauseMenuInput();
        playerInput.SwitchToDynamicUpdateMode();
    }

    public void Unpause()
    {
        OnResumeButtonClick();
    }

    public void OpenBag()
    {
        Debug.Log("OpenBag");
        HPCanvas.enabled = false;
        MapCanvas.enabled = false;
        myBag.SetActive(true);
        playerInput.EnablePauseMenuInput();
        playerInput.SwitchToDynamicUpdateMode();
    }

    public void CloseBag()
    {
        Debug.Log("CloseBag");
        HPCanvas.enabled = true;
        MapCanvas.enabled = true;
        myBag.SetActive(false);
        playerInput.EnableGameplayInputs();
        //playerInput.SwitchToFixedUpdateMode();
    }

    void OnResumeButtonClick()
    {
        Debug.Log("UnPause");
        Time.timeScale = 1f;
        HPCanvas.enabled = true;
        MapCanvas.enabled = true;
        menusCanvas.enabled = false;
        playerInput.EnableGameplayInputs();
        //playerInput.SwitchToFixedUpdateMode();
    }

    void OnOptionsButtonClick()
    {
        Debug.Log("OptionClick");
        //
        optionPanel.SetActive(true);

    }

    void OnMainMenuButtonClick()
    {
        Debug.Log("MainMenuClick");
        Time.timeScale = 1f;
        menusCanvas.enabled = false;
        loadEventSO.StartLoadRequestEvent(scene2go, pos2go, true);
        startmenu.SetActive(true);

        // Load Main Menu Scene
        //SceneLoader.instance.LoadMainMenuScene();
    }

}
