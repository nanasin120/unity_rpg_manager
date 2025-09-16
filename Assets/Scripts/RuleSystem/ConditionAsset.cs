using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ConditionType
{
    None,           // Nothing → None이 더 자연스러움
    RequiresQuest,  // QuestRequired → RequiresQuest
    RequiresItem,   // ItemRequired → RequiresItem
    RequiresFlag    // FlagRequired → RequiresFlag
}

public interface ICondition
{
    bool IsMet();
}

[CreateAssetMenu(menuName = "Conditions/ConditionAsset")]
public class ConditionAsset : ScriptableObject, ICondition
{
    public ConditionType conditionType;

    [Header("Quest Requirement")]
    public string requiredQuest;      // questName → requiredQuest

    [Header("Item Requirement")]
    public string requiredItem;       // itemName → requiredItem
    public int requiredItemAmount;    // itemAmount → requiredItemAmount

    [Header("Flag Requirement")]
    public string requiredFlag;       // flagName → requiredFlag

    public bool IsMet()
    {
        switch (conditionType)
        {
            case ConditionType.None: return true;

            case ConditionType.RequiresQuest:
                return QuestManager.instance.IsQuestCompleted(requiredQuest);

            case ConditionType.RequiresItem:
                return InventoryManager.instance.HasEnoughItem(requiredItem, requiredItemAmount);

            case ConditionType.RequiresFlag:
                return FlagManager.instance.GetFlag(requiredFlag);
                
            default: return false;
        }
    }
}
