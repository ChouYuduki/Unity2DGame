using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Bag", menuName = "Inventory/New Inventory")]
public class BagSysInfo : ScriptableObject
{
    public List<ItemInfo> itemList = new List<ItemInfo>();
}
