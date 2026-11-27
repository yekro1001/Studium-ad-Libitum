using NaughtyAttributes;
using System;
using System.Collections.Immutable;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct StoryStruct
{
    public SongScriptable song;
    public bool hasCutScene;
    [EnableIf("hasCutScene")]
    [AllowNesting()]
    public int whichCutscene;
    public bool isBonusDay;
}

public class StoryManager : MonoBehaviour
{
    [HideInInspector]
    public static StoryManager instance;
    [SerializeField]
    private StoryStruct[] songOrder;

    public int cutsceneIndex = 0;
    [HideInInspector]
    public bool playEndDayCutscene;
    [HideInInspector]

    public ImmutableArray<StoryStruct> SongOrder => songOrder.ToImmutableArray();


    public Grades CurrentSongGrade(int levelIndex, Difficulty diff)
    {
        Grades songGrade = SaveManager.Save.highScoreInfo.ContainsKey(new() { songName = songOrder[levelIndex].song.name, mapDifficulty = diff  }) ? SaveManager.Save.highScoreInfo[new() { songName = songOrder[levelIndex].song.name, mapDifficulty = diff }].grade : Grades.Nothing;
        return songGrade;
    }
    public Grades GradeAverage(Difficulty diff)
    {
        Debug.Log(" grade sum: " + ((int)CurrentSongGrade(1, diff) + (int)CurrentSongGrade(2, diff)));
        Grades gradeAverage = (Grades)(((int)CurrentSongGrade(1, diff) + (int)CurrentSongGrade(2,diff))/2);
        Debug.Log("the average grade: " + gradeAverage.ToString());
        return gradeAverage;
    }


    public int GetSongIndex(int cutSceneIndex)
    {
        SongScriptable currentSong = songOrder[0].song;
        for (int i =0; i< songOrder.Length; i++)
        {
            if (songOrder[i].whichCutscene == cutSceneIndex)
            {
                return i;
            }
        }
        return 0;
    }
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(instance);
    }

    
}
