using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Action 인터페이스 → IAction으로 변경, 메서드 이름도 직관적으로
public interface IAction
{
    void Execute();
}

// ScriptableObject 구현체
[CreateAssetMenu(menuName = "Actions/ActionAsset")]
public class ActionAsset : ScriptableObject, IAction
{
    [Header("Dialogue to Show")]
    public Dialogue_Lines dialogueLines;  // dialogue → dialogueLines, 복수형이 더 명확

    public void Execute()
    {
        DialogManager.instance.ShowDialog(dialogueLines);
    }
}
