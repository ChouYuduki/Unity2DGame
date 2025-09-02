using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Event Listen")]
    public Canvas HpCanvas;
    public Canvas MapCanvas;

    public SceneLoadEventSO unloadedSceneEvent;
    public VoidEventSO loadDataEvent;

    [Header("Components")]
    public Canvas gameOverCanvas;
    [SerializeField] PlayerInput playerInput;
    //public GameObject restartBtn;

    private void OnEnable()
    {
        unloadedSceneEvent.LoadRequestEvent += OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised += OnLoadDataEvent;
    }

    private void OnDisable()
    {
        unloadedSceneEvent.LoadRequestEvent -= OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised -= OnLoadDataEvent;
    }

    void OnLoadDataEvent()
    {
        gameOverCanvas.enabled = false;
        Time.timeScale = 1f;
        playerInput.EnableGameplayInputs();
    }

    void OnUnLoadedSceneEvent(GameSceneSO sceneToLoad, Vector3 arg1, bool arg2)
    {
        var isMenu = sceneToLoad.sceneType == SceneType.Menu;
            Debug.Log(isMenu);
            HpCanvas.enabled = !isMenu;
            MapCanvas.enabled = !isMenu;
        
    }

}
