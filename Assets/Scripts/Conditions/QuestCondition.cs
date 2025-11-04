using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICondition
{
    bool IsMet();
}

[System.Serializable]
public class QuestCondition : ICondition
{
    public string requiredQuest;  

    public bool IsMet()
    {
        return QuestManager.instance.IsQuestCompleted(requiredQuest);
    }
}
