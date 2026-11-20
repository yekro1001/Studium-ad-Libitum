using UnityEngine;
using FMODUnity;

[CreateAssetMenu(fileName = "DistractionSFXScriptable", menuName = "Scriptable Objects/DistractionSFX")]
public class DistractionSFXScriptable : ScriptableObject
{
    public string distractionName;
    public EventReference sfxEvent;
}
