using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

//[CustomEditor(typeof(ConditionAsset))]
public class IConditionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // ConditionAsset condition = (ConditionAsset)target;

        // condition.conditionType = (ConditionType)EditorGUILayout.EnumPopup("Condition Type", condition.conditionType);

        // switch (condition.conditionType)
        // {
        //     case ConditionType.RequiresQuest:
        //         condition.requiredQuest = EditorGUILayout.TextField("Quest Name", condition.requiredQuest);
        //         break;
        //     case ConditionType.RequiresItem:
        //         condition.requiredItem = EditorGUILayout.TextField("Item Name", condition.requiredItem);
        //         condition.requiredItemAmount = EditorGUILayout.IntField("Item Amount", condition.requiredItemAmount);
        //         break;
        //     case ConditionType.RequiresFlag:
        //         condition.requiredFlag = EditorGUILayout.TextField("Flag Name", condition.requiredFlag);
        //         break;
        //     case ConditionType.None:
        //         break;
        //     default:
        //         break;
        // }

        // if (GUI.changed)
        // {
        //     EditorUtility.SetDirty(condition);
        // }
    }
}
