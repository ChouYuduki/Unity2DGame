using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour, ISaveable
{
    public Transform playerTrans;
    public Vector3 firstPosition;
    public Canvas gameOverCanvas;
    [SerializeField] GameObject startmenu;

    [Header("Event Listen")]
    public SceneLoadEventSO loadEventSO;
    public GameSceneSO firstLoadScene;
    public VoidEventSO backTomenuEvent;

    [Header("Event Broadcast")]
    public VoidEventSO afterSceneLoadedEvent;
    public FadeEventSO fadeEventSO;
    public SceneLoadEventSO unloadedSceneEvent;

    private GameSceneSO currentScene;
    private GameSceneSO scene2load;
    private Vector3 pos2go;
    
    private bool iffade;
    private bool ifIsLoading;

    public float fadeTime;

    private void Start()
    {
        NewGame();
    }

    private void Awake()
    {
        
        //currentScene = firstLoadScene;
        // currentScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive);

    }

    private void OnEnable()
    {
        loadEventSO.LoadRequestEvent += OnLoadRequestEvent;
        backTomenuEvent.OnEventRaised += OnBackToMenuEvent;

        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }

    private void OnDisable()
    {
        loadEventSO.LoadRequestEvent -= OnLoadRequestEvent;
        backTomenuEvent.OnEventRaised -= OnBackToMenuEvent;

        ISaveable saveable = this;
        saveable.UnRegisterSaveData();
    }

    private void NewGame()
    {
        Debug.Log("NewGame");
        scene2load = firstLoadScene;
        OnLoadRequestEvent(scene2load, firstPosition, true);
    }

    // go to a new Scene
    void OnLoadRequestEvent(GameSceneSO scene2go, Vector3 pos2go, bool iffade)
    {
        if(ifIsLoading) { return; }

        ifIsLoading = true;
        this.scene2load = scene2go;
        this.pos2go = pos2go;
        this.iffade = iffade;
        if(currentScene != null) { StartCoroutine(UnLoadOldScene()); }
        else { LoadNewScene(); }
    }

    void OnBackToMenuEvent()
    {
        Debug.Log("Here!!!BACK");
        gameOverCanvas.enabled = false;
        Time.timeScale = 1f;
        scene2load = firstLoadScene;
        loadEventSO.StartLoadRequestEvent(scene2load, firstPosition, true);
        startmenu.SetActive(true);

    }

    // making sure wait until finish unloading an old scene, then load a new scene

    private IEnumerator UnLoadOldScene()
    {
        if (iffade)
        {
            fadeEventSO.FadeIn(fadeTime);
        }

        yield return new WaitForSeconds(fadeTime);

        unloadedSceneEvent.StartLoadRequestEvent(scene2load, pos2go, true);


        if (currentScene != null) { yield return currentScene.sceneReference.UnLoadScene(); }
        
        // close player, in case errors
        playerTrans.gameObject.SetActive(false);

        LoadNewScene();

    }
    
    private void LoadNewScene()
    {
        var loadingOption = 
            scene2load.sceneReference.LoadSceneAsync(LoadSceneMode.Additive, true);
        loadingOption.Completed += WhenSceneLoadCompleted;
    }

    private void WhenSceneLoadCompleted(AsyncOperationHandle<SceneInstance> obj)
    {
        currentScene = scene2load;

        playerTrans.position = pos2go;

        playerTrans.gameObject.SetActive(true);
        if (iffade)
        {
            fadeEventSO.FadeOut(fadeTime);
        }

        ifIsLoading = false;

        // inform all listener what event to be done
        afterSceneLoadedEvent.RaiseEvent(); 
    }

    public DataDefination GetDataID()
    {
        return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        data.SaveGameScene(currentScene);
    }

    public void LoadData(Data data)
    {
        var playerID = playerTrans.GetComponent<DataDefination>().ID;
        if (data.charaPosDict.ContainsKey(playerID))
        {
            pos2go = data.charaPosDict[playerID].ToVector3();
            scene2load = data.GetSavedScene();

            OnLoadRequestEvent(scene2load, pos2go, true);
        }
    }


}
