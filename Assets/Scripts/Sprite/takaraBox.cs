using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class takaraBox : MonoBehaviour
{
    public GameObject itemCanvas;
    public GameObject icon;

    private bool _canCheck;
    private bool _ifOpened;
    private bool _canToggleCanvas = false;

    private Animator _anim;

    [SerializeField] AudioClip OpenSound;


    // Start is called before the first frame update
    void Start()
    {
        
        _anim = GetComponent<Animator>();
        _ifOpened = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Pressed E");
            if (_canCheck && !_ifOpened && !_canToggleCanvas)
            {
                _anim.SetTrigger("TakaraAnimOpenTrigger");

                _ifOpened = true;

                itemCanvas.SetActive(true);
                _canToggleCanvas = true;

                DialogEffectsPlayer.DialogAudioSource.PlayOneShot(OpenSound);
            }
            else if (_canToggleCanvas)
            {
                StartCoroutine(WaitAndToggleCanvas());
            }
        }
        if(_ifOpened)
        {
            icon.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !_ifOpened)
        {
            icon.SetActive(true);
            _canCheck = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            icon.SetActive(false);
            _canCheck = false;
        }
    }

    IEnumerator WaitAndToggleCanvas()
    {
        yield return new WaitForSeconds(0.5f);
        
        itemCanvas.SetActive(!itemCanvas.activeSelf);
        _canToggleCanvas = false;
    }

}
