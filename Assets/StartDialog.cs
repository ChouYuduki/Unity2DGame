using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartDialog : MonoBehaviour
{
    public GameObject icon;
    public GameObject talkUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        icon.SetActive(true);   
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        icon.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(icon.activeSelf && Input.GetKeyDown(KeyCode.V))
        {
            talkUI.SetActive(true);
        }
    }
}
