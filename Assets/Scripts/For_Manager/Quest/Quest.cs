using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum QuestStatus { NotStarted, InProgress, Completed, AfterCompleted }

[System.Serializable]
public class Quest
{
    public string questID;
    public string questName;
    public QuestStatus status;
    public string flagOnComplete; // 완료 시 켤 플래그
}