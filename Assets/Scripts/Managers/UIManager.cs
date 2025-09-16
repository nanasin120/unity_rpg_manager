using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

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
    }

    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public Text dialogueText;

    [Header("Quest UI")]
    public GameObject questPanel;
    public Text questText;

    [Header("Inventory UI")]
    public GameObject inventoryPanel;
    public Transform inventoryContent;
    public GameObject inventorySlotPrefab;

    // 대화 표시
    public void ShowDialogue(string text)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = text;
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    // 퀘스트 표시
    public void ShowQuest(string text)
    {
        questPanel.SetActive(true);
        questText.text = text;
    }

    public void HideQuest()
    {
        questPanel.SetActive(false);
    }

    // 인벤토리 표시
    public void RefreshInventory(Dictionary<string,int> items, List<Item> itemData)
    {
        foreach(Transform child in inventoryContent)
            Destroy(child.gameObject);

        foreach(var kvp in items)
        {
            Item item = itemData.Find(i => i.itemID == kvp.Key);
            if(item != null)
            {
                GameObject slot = Instantiate(inventorySlotPrefab, inventoryContent);
                slot.GetComponentInChildren<Text>().text = $"{item.itemName} x{kvp.Value}";
                slot.GetComponentInChildren<Image>().sprite = item.icon;
            }
        }
    }
}
