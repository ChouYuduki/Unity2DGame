using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering.Universal;

public class Trap : MonoBehaviour
{
    HP_Controller hpController;

    private void Start()
    {
        hpController = GetComponentInChildren<HP_Controller>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerAttack")
        {
            float currentHP = hpController.GetCurrentHP();
            Debug.Log("Skeleton's current HP is: " + currentHP);

            currentHP -= 20;
            if (currentHP > 0)
            {

                hpController.SkeleHPChange(currentHP);
              
            }

        }
    }
}
