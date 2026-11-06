using UnityEngine;

[CreateAssetMenu(fileName = "SongScriptable", menuName = "Scriptable Objects/Song")]
public class SongScriptable : ScriptableObject
{
    public string songName;
    public string songArtist;
    public AudioClip songClip; // todo make into FMOD event
    public string mapper;
    public Note[] notes;
}
