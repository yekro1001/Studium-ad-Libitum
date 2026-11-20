using System;
using System.Collections.Immutable;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class StoryObject
{
    public SongScriptable song;
    public int whichCutscene = 0;   
}
public class StoryManager : MonoBehaviour
{
    [HideInInspector]
    public static StoryManager instance;
    [SerializeField]
    private StoryObject[] songOrder;

    private int songIndex = 0;

    [SerializeField]
    private Button button;

    
    [HideInInspector]
    public bool inStoryMode = false;

    public ImmutableArray<StoryObject> SongOrder => songOrder.ToImmutableArray();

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
            if (songOrder[songIndex].song  != null)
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

                PlayerPrefs.SetString("selectedSong", songOrder[songIndex].song.name);
                SceneManager.LoadScene("Game");
            }
            else
            {
                 SceneManager.LoadScene("Cutscene");
            }
            songIndex++;
           
        }
        else
        {
            inStoryMode = false;
            SceneManager.LoadScene("MainMenu");
        }

        
    }

    public int GetCutscene()
    {
        return songOrder[songIndex-1].whichCutscene;
    }
}
