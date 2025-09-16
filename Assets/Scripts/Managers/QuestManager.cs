using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public List<Quest> questList = new List<Quest>();

    public void StartQuest(string questID)
    {
        Quest quest = questList.Find(q => q.questID == questID);
        if (quest != null && quest.status == QuestStatus.NotStarted)
        {
            quest.status = QuestStatus.InProgress;
            Debug.Log($"퀘스트 시작: {quest.questName}");
        }
    }

    public void CompleteQuest(string questID)
    {
        Quest quest = questList.Find(q => q.questID == questID);
        if (quest != null && quest.status == QuestStatus.InProgress)
        {
            quest.status = QuestStatus.Completed;
            Debug.Log($"퀘스트 완료: {quest.questName}");

            // 완료 시 플래그 켜기
            if (!string.IsNullOrEmpty(quest.flagOnComplete))
            {
                FlagManager.instance.SetFlag(quest.flagOnComplete, true);
            }
        }
    }

    public bool IsQuestCompleted(string questID)
    {
        Quest quest = questList.Find(q => q.questID == questID);
        if (quest != null && quest.status == QuestStatus.Completed)
        {
            return true;
        }
        else
        {
            if (quest == null) Debug.Log(questID + "가 존재하지 않습니다.");
            else Debug.Log(questID + "의 현재 상태가 " + quest.status + "입니다.");
            return false;
        }
    }

    public List<QuestSaveData> GetQuestSaveData()
    {
        List<QuestSaveData> QuestData = new List<QuestSaveData>();

        foreach (var data in questList)
        {
            QuestSaveData d = new QuestSaveData();
            d.questID = data.questID;
            d.questName = data.questName;
            d.status = data.status;
            d.flagOnComplete = data.flagOnComplete;
            QuestData.Add(d);
        }

        return QuestData;
    }

    public void LoadQuestSaveData(List<QuestSaveData> QuestData)
    {
        questList.Clear();

        foreach (var data in QuestData)
        {
            Quest d = new Quest();
            d.questID = data.questID;
            d.questName = data.questName;
            d.status = data.status;
            d.flagOnComplete = data.flagOnComplete;
            questList.Add(d);
        }
    }
}
