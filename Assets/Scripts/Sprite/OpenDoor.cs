using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.InputSystem;

public class OpenDoor : MonoBehaviour
{
    bool ifAroundDoor = false;
    public GameObject canvas;
    public int Scene_index = 0;
    //public event System.Action DoorOpendDel;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ifAroundDoor = true;
            Debug.Log("is around door!");
            canvas.SetActive(true);
            
            //if(DoorOpendDel != null) { DoorOpendDel.Invoke(); }

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ifAroundDoor = false;
            canvas.SetActive(false);
        }
    }

    public bool IsDoorOpen()
    {
        return ifAroundDoor;
    }
}
