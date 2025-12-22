using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName ="TrueCondition", menuName = "Scriptable Object/Condition/TrueCondition")]
public class TrueCondition : ICondition
{
    public override bool IsMet()
    {
        return true;
    }
}
