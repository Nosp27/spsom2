using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/DialogueData")]
public class DialogueData : ScriptableObject
{
    [TextArea] public List<string> TextFrames;
}
