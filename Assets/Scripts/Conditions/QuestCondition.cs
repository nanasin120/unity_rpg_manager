using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ICondition : ScriptableObject
{
    public abstract bool IsMet();
}

[System.Serializable]
[CreateAssetMenu(fileName ="QuestCondition", menuName = "Scriptable Object/Condition/QuestCondition")]
public class QuestCondition : ICondition
{
    public string requiredQuest;  

    public override bool IsMet()
    {
        return QuestManager.instance.IsQuestCompleted(requiredQuest);
    }
}
