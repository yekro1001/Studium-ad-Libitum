using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "TutorialScriptable", menuName = "Scriptable Objects/Tutorial")]
public class TutorialData : ScriptableObject
{
    public int order;
    [ResizableTextArea]
    public string[] contents;
    public Sprite[] sprites;
}
