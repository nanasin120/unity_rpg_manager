using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public Dictionary<string,bool> flagData;
    public List<QuestSaveData> questData;
    public Dictionary<string,int> inventoryData;
}

[System.Serializable]
public class QuestSaveData
{
    public string questID;
    public string questName;
    public QuestStatus status;
    public string flagOnComplete; // 완료 시 켤 플래그
    //public QuestObjective[] objectives;
}


public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager instance;
    private string savePath;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.playerPosition = PlayerManager.instance.transform.position;
        data.flagData = FlagManager.instance.GetAllFlags();
        data.questData = QuestManager.instance.GetQuestSaveData();
        data.inventoryData = InventoryManager.instance.GetAllItems();

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("게임 저장 완료");
    }

    public void LoadGame()
    {
        if(!File.Exists(savePath))
        {
            Debug.Log("저장 데이터 없음");
            return;
        }

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        PlayerManager.instance.transform.position = data.playerPosition;
        FlagManager.instance.SetAllFlags(data.flagData);
        QuestManager.instance.LoadQuestSaveData(data.questData);
        InventoryManager.instance.LoadItems(data.inventoryData);

        Debug.Log("게임 불러오기 완료");
    }
}
