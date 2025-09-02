using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Witch : MonoBehaviour, IInteractable
{
    Animator _anim;
    // [SerializeField] GameObject DialogBox;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        
    }

    public void TriggerAction()
    {
        Debug.Log("press E");
        var obj = GameObject.FindWithTag("DiaglogBox");
        if(obj != null)
        {
            foreach (Transform child in obj.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
        else { Debug.Log("Dialog is NULL"); }
        
    }
    
}
