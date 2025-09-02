using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/*
  Using this Event Script to write which position to go, if need transition effect,etc
 */

[CreateAssetMenu(menuName = "Data/Event/SceneLoadEventSO")]
public class SceneLoadEventSO : ScriptableObject
{
    public UnityAction<GameSceneSO, Vector3, bool> LoadRequestEvent;

    public void StartLoadRequestEvent(GameSceneSO scene2Load, Vector3 pos2go, bool iffade)
    {
        LoadRequestEvent?.Invoke(scene2Load, pos2go, iffade);
    }
    

 
}
