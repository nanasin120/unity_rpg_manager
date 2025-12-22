using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName ="ItemCondition", menuName = "Scriptable Object/Condition/ItemCondition")]
public class ItemCondition : ICondition
{
    public string requiredItem;       // itemName → requiredItem
    public int requiredItemAmount; 
    public override bool IsMet()
    {
        return InventoryManager.instance.HasEnoughItem(requiredItem, requiredItemAmount);
    }
}
