using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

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

    private Dictionary<string, int> itemDict = new Dictionary<string, int>();

    public void AddItem(Item item, int amount = 1)
    {
        if (itemDict.ContainsKey(item.itemID))
        {
            itemDict[item.itemID] += amount;
        }
        else
        {
            itemDict.Add(item.itemID, amount);
        }

        Debug.Log($"아이템 획득: {item.itemName} x {amount}");
    }

    public bool HasItem(string itemID)
    {
        if (itemDict.ContainsKey(itemID)) return true;
        else return false;
    }

    public bool HasEnoughItem(string itemID, int amount)
    {
        if (itemDict.ContainsKey(itemID))
        {
            if (itemDict[itemID] >= amount) return true;
            else return false;
        }
        else return false;
    }

    public bool RemoveItem(string itemID, int amount = 1)
    {
        if (itemDict.ContainsKey(itemID))
        {
            if (itemDict[itemID] >= amount)
            {
                Debug.Log($"아이템 사용: {itemID} x {amount}");
                itemDict[itemID] -= amount;
                if (itemDict[itemID] <= 0) itemDict.Remove(itemID);
                return true;
            }
            else
            {
                Debug.Log($"아이템 부족: {itemID}");
                return false;
            }
        }
        Debug.Log($"아이템 존재하지 않음: {itemID}");
        return false;
    }

    public int GetItemAmount(Item item)
    {
        if (itemDict.ContainsKey(item.itemID)) return itemDict[item.itemID];
        return 0;
    }

    public Dictionary<string, int> GetAllItems()
    {
        return itemDict;
    }

    public void LoadItems(Dictionary<string, int> data)
    {
        itemDict = data;
    }
}
