using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public ItemInfo slotItem;
    public Image slotImage;
    public TMP_Text slotNum;
    
    public void ItemOnClicked()
    {
        BagManager.UpdateItemInfo(slotItem.itemInfo);
    }
}
