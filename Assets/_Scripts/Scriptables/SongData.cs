using UnityEngine;
using FMODUnity;

[CreateAssetMenu(fileName = "SongScriptable", menuName = "Scriptable Objects/Song")]
public class SongScriptable : ScriptableObject
{
    public string songName;
    public string songArtist;
    public EventReference songEvent; // todo make into FMOD event
    public string mapper;
    public TextAsset map;
    public Difficulty mapDifficulty;
}
