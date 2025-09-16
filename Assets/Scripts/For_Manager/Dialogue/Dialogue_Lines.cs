using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Dialogue_Lines
{
    [TextArea]
    public string[] lines;          // 대사내용
    public Sprite[] sprites;        // 일단 제외
    public bool isPerson = true;
    public float typeDelay = 0.1f;
    
    public string flagRequired;     // 필요 플래그 이름
    public bool flagValue;          // 플래그 값 조건
}
