using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Dialogue", menuName ="Dialogue/Dialogue")]
public class Dialogue : ScriptableObject
{
    [SerializeField] public Dialogue_Lines[] lines;
}
