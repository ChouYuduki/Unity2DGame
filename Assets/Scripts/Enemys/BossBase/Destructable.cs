using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructable : MonoBehaviour
{
    float currentHP = 100f;
    private CinemachineImpulseSource impulseSource;
    bool hasDie;
    Animator _anim;
    // Start is called before the first frame update
    void Start()
    {
        hasDie = false;
        _anim = GetComponentInChildren<Animator>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "PlayerAttack" && !hasDie)
        {
            
            Debug.Log("Boss current HP is "+ currentHP);

            currentHP -= 5;

            if(currentHP > 0)
            {
                CameraShakeManager.instance.CameraShake(impulseSource);
                _anim.Play("Boss_Hurt");
            }
            else
            {
                if(!hasDie)
                {
                    hasDie = true;
                    currentHP = 0;
                    _anim.SetTrigger("Die");
                }
            }
        }
    }

}
