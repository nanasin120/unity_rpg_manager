using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour
{
    public static FlagManager instance;
    private Dictionary<string, bool> flagDict = new Dictionary<string, bool>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 이동해도 유지
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // 플래그가 들어오면 그걸 value로 바꿈
    // 만약 플래그가 없으면 새로 만들어줌
    public void SetFlag(string flagName, bool value)
    {
        if (flagDict.ContainsKey(flagName))
        {
            flagDict[flagName] = value;
        }
        else
        {
            flagDict.Add(flagName, value);
        }
    }

    // 플래그가 들어오면 value를 반환함 true인지 false인지
    // 없으면 그냥 false를 반환
    public bool GetFlag(string flagName)
    {

        if (flagDict.ContainsKey(flagName))
        {
            return flagDict[flagName];
        }
        else
        {
            SetFlag(flagName, false);
        }
        return false;
    }
    public Dictionary<string, bool> GetAllFlags()
    {
        return flagDict;
    }
    public void SetAllFlags(Dictionary<string, bool> newFlags)
    {
        flagDict = newFlags;
    }
}
