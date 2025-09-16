using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Item
{
    public string itemID;
    public string itemName;
    public Sprite icon;
    public bool isQuestItem; // 퀘스트용 아이템인지
    public int maxStack = 1;
}