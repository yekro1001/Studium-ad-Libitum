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

    public ImmutableArray<StoryStruct> SongOrder => songOrder.ToImmutableArray();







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
