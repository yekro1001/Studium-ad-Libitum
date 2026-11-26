using FMODUnity;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SongScriptable", menuName = "Scriptable Objects/Song")]
public class SongScriptable : ScriptableObject
{
    public string songName;
    public string songArtist;
    public EventReference songEvent;
    [SerializeField]
    public Dictionary<Difficulty, MapInfo> maps;
    public int winningScore;
    public int maxGradeScore;
    [SerializeField]
    public Dictionary<float, TutorialData> timesAndTutorials; // when using remember to make a copy with new(timesAndTutorials)
}
