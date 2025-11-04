using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAction
{
    void Execute();
}

[System.Serializable]
public class ShowDialogueAction : IAction
{
    public Dialogue_Lines dialogueLines;
    public void Execute()
    {
        DialogManager.instance.ShowDialog(dialogueLines);
    }
}
