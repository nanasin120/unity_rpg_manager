using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FlagCondition : ICondition
{
    public string requiredFlag;       // flagName → requiredFlag

    public bool IsMet()
    {
        return FlagManager.instance.GetFlag(requiredFlag);
    }
}
