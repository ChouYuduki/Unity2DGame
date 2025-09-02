using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignE1 : MonoBehaviour
{
    private Animator _anim;
    [SerializeField] PlayerInput playerInput;

    public Transform playerTrans;
    public GameObject signSprite;
    private IInteractable targetItem; // Item to check, NPC, chest, Door , etc
    
    private bool canPress;
    

    private void Awake()
    {
        _anim = signSprite.GetComponent<Animator>();
    }

    private void Update()
    {
        signSprite.SetActive(canPress);
        signSprite.transform.localScale = playerTrans.localScale;

        if (playerInput.Check && canPress)
        {
            targetItem.TriggerAction();
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.CompareTag("canCheck"))
        {
            
            canPress = true;
            targetItem = collision.GetComponent<IInteractable>();
            // after get Interface,can directly use inter func

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
            canPress = false;
        
    }

}
