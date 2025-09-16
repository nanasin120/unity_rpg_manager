using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerInstantiator : MonoBehaviour
{
    void Awake()
    {
        // FlagManager
        if (AudioManager.instance == null)
        {
            GameObject go = new GameObject("AudioManager");
            go.AddComponent<AudioManager>();
        }

        // QuestManager
        if (DialogManager.instance == null)
        {
            GameObject go = new GameObject("DialogManager");
            go.AddComponent<DialogManager>();
        }

        
        if (FlagManager.instance == null)
        {
            GameObject go = new GameObject("FlagManager");
            go.AddComponent<FlagManager>();
        }

        // UIManager
        if (GameManager.instance == null)
        {
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        if (InventoryManager.instance == null)
        {
            GameObject go = new GameObject("InventoryManager");
            go.AddComponent<InventoryManager>();
        }

        if (PlayerManager.instance == null)
        {
            GameObject go = new GameObject("PlayerManager");
            go.AddComponent<PlayerManager>();
        }

        if (QuestManager.instance == null)
        {
            GameObject go = new GameObject("QuestManager");
            go.AddComponent<QuestManager>();
        }

        if (SceneManagerCustom.instance == null)
        {
            GameObject go = new GameObject("SceneManagerCustom");
            go.AddComponent<SceneManagerCustom>();
        }

        if (UIManager.instance == null)
        {
            GameObject go = new GameObject("UIManager");
            go.AddComponent<UIManager>();
        }

        if (SaveLoadManager.instance == null)
        {
            GameObject go = new GameObject("SaveLoadManager");
            go.AddComponent<SaveLoadManager>();
        }
    }
}
