using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName ="GetItemAction", menuName = "Scriptable Object/Action/GetItemAction")]
public class GetItemAction : IAction
{
    public override void Execute()
    {
        Debug.Log("아이템을 얻었습니다.");
    }
}
