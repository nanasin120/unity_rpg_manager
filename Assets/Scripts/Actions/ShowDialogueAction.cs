using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IAction : ScriptableObject
{
    public abstract void Execute();
}

[System.Serializable]
[CreateAssetMenu(fileName ="ShowDialogueAction", menuName = "Scriptable Object/Action/ShowDialogueAction")]
public class ShowDialogueAction : IAction
{
    public Dialogue_Lines dialogueLines;
    public override void Execute()
    {
        DialogManager.instance.ShowDialog(dialogueLines);
    }
}
