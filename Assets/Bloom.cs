using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Bloom : MonoBehaviour
{
    private Animator _anim;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnEnable()
    {
        _anim = GetComponent<Animator>();
        if (_anim == null)
        {
            Debug.LogError("Animator component not found!");
        }
        _anim.Play("Bloom"); 
    }

    // Update is called once per frame
    public void DisAbleObject()
    {
        gameObject.SetActive(false);
        
    }
}
