using FMODUnity;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SongScriptable", menuName = "Scriptable Objects/Song")]
public class SongScriptable : ScriptableObject
{
    public string songName;
    public string songArtist;
    public EventReference songEvent;
    public string mapper;
    [Required]
    public TextAsset map;
    public Difficulty mapDifficulty;
    [SerializeField]
    public Dictionary<float, TutorialData> timesAndTutorials; // when using remember to make a copy with new(timesAndTutorials)
}
