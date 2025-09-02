using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemOnWorld : MonoBehaviour
{
    public ItemInfo thisItem;
    public BagSysInfo playerBag;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("enter");
        if (collision.gameObject.CompareTag("Player"))
        {
            
            AddNewItem();
            Destroy(gameObject);
        }
    }


    public void AddNewItem()
    {
        if(!playerBag.itemList.Contains(thisItem))
        {
            playerBag.itemList.Add(thisItem);
            BagManager.CreateNewItem(thisItem);
            thisItem.itemHeldNum++;
        }
        else
        {
            thisItem.itemHeldNum++;
        }

        BagManager.RefreshItem();
    }

}
