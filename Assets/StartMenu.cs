using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenu : MonoBehaviour
{
    private void Awake()
    {
        StartMenuUIController.instance.gameObject.SetActive(true);
    }
}
