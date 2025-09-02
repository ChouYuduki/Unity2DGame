using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportWhitePortal : MonoBehaviour, IInteractable
{
    public SceneLoadEventSO loadEventSO;
    public GameSceneSO scene2go;
    public Vector3 pos2go;

    public void TriggerAction()
    {
        Debug.Log("Tele");
        loadEventSO.StartLoadRequestEvent(scene2go, pos2go, true);
        // call here, listen in SceneLoader.cs
    }
}
