using NaughtyAttributes;
using System;
using System.Collections.Immutable;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct StoryStruct
{
    public SongScriptable song;
    public bool hasCutScene;
    [EnableIf("hasCutScene")]
    [AllowNesting()]
    public int whichCutscene;   
}
public class StoryManager : MonoBehaviour
{
    [HideInInspector]
    public static StoryManager instance;
    [SerializeField]
    private StoryStruct[] songOrder;

    private int songIndex = 0;
    private bool hasPlayedFirstAction;

    [SerializeField]
    private Button button;

    
    [HideInInspector]
    public bool inStoryMode = false;

    public ImmutableArray<StoryStruct> SongOrder => songOrder.ToImmutableArray();







    void Start()
    {
        if(instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(instance);

        if(button != null)
        {
            button.onClick.AddListener(() =>
            {
                NextScene();
                inStoryMode = true;
            });
        }
    }

    private bool IsFirstSong()
    {
        bool first = true;
        for (int i = 0; i < songOrder.Length; i++) 
        {
            if(i >= songIndex)
            {
                break;
            }

            if (songOrder[i].song != null)
            {
                first = false;
            }
        }

        return first;
    }
    public void NextScene()
    {
        if (songIndex < songOrder.Length)
        {
            if (songOrder[songIndex].song  != null && (hasPlayedFirstAction == songOrder[songIndex].hasCutScene))
            {
                if (IsFirstSong())
                {

                    PlayerPrefs.SetInt("includeTutorials", 1);
                    Debug.Log("enableTutorial");
                }
                else
                {
                    PlayerPrefs.DeleteKey("includeTutorials");
                    Debug.Log("Tutorial Disable");
                }
                hasPlayedFirstAction = false;
                PlayerPrefs.SetString("selectedSong", songOrder[songIndex].song.name);
                songIndex++;

                SceneManager.LoadScene("Game");
            }
            else
            {
                 SceneManager.LoadScene("Cutscene");
            }
           
        }
        else
        {
            hasPlayedFirstAction = false;
            inStoryMode = false;
            SceneManager.LoadScene("MainMenu");
        }

        
    }

    public int GetCutscene()
    {
        hasPlayedFirstAction = true;
        int cutscene = songIndex;
        
        if (songOrder[songIndex].song == null)
        {
            songIndex++;
        }

        return songOrder[cutscene].whichCutscene;
    }
}
