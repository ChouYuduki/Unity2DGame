using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gipsy : MonoBehaviour, IInteractable
{
    Animator _anim;

    private void Awake()
    {
        _anim = GetComponent<Animator>();        
    }

    public void TriggerAction()
    {
        
    }

}
