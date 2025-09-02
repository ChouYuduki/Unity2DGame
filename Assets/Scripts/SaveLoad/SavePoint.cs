using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePoint : MonoBehaviour,IInteractable
{
    [Header("Broadcast")]
    public VoidEventSO saveGameEvent;

    [Header("parameters")]
    bool isDone;

    public GameObject blueLight;

    private void OnEnable()
    {
        if (isDone) { blueLight.SetActive(true); }
        else { blueLight.SetActive(false); }
    }

    public void TriggerAction()
    {
        if(!isDone)
        {
            isDone = true;
            blueLight.SetActive(true);

            saveGameEvent.RaiseEvent();

            Debug.Log("Here Save Data");

            this.gameObject.tag = "Untagged";

        }
    }

}
