using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemCondition : ICondition
{
    public string requiredItem;       // itemName → requiredItem
    public int requiredItemAmount; 
    public bool IsMet()
    {
        return InventoryManager.instance.HasEnoughItem(requiredItem, requiredItemAmount);
    }
}
