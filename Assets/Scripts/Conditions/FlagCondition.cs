using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName ="FlagCondition", menuName = "Scriptable Object/Condition/FlagCondition")]
public class FlagCondition : ICondition
{
    public string requiredFlag;       // flagName → requiredFlag

    public override bool IsMet()
    {
        return FlagManager.instance.GetFlag(requiredFlag);
    }
}
