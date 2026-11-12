using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "TutorialScriptable", menuName = "Scriptable Objects/Tutorial")]
public class TutorialData : ScriptableObject
{
    public int order;
    [ResizableTextArea]
    public string content;
    public bool hasImage;
    [ShowIf("hasImage")]
    [Required]
    public Sprite sprite;
}
