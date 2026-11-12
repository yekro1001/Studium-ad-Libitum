using UnityEngine;
using FMODUnity;
using NaughtyAttributes;

[CreateAssetMenu(fileName = "SongScriptable", menuName = "Scriptable Objects/Song")]
public class SongScriptable : ScriptableObject
{
    public string songName;
    public string songArtist;
    [Required]
    public EventReference songEvent;
    public string mapper;
    [Required]
    public TextAsset map;
    public Difficulty mapDifficulty;
}
