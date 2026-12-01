using FMOD.Studio;
using FMODUnity;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class CutsceneObject
{
    [SerializeField]
    private string nameOfCutscene;
    public int[] endCutSceneIndex;
    public Sprite[] frames;


    public string GetCutScnName()
    {
        return nameOfCutscene;
    }

}

[Serializable]
public class CutsceneSoundEffects
{
    public EventReference cutsceneSoundEffect; // the sound effect
    public string cutsceneNameSFX; // all the cutscenes the sound gets played in // use nameOfCutscene here later // only one per soundeffect
    public int[] frameSFXIndex; // all the frames the sound gets played in 

}

public class CutsceneManager : MonoBehaviour
{
    [HideInInspector]
    public static CutsceneManager instance;
    [HideInInspector]
    public bool isPlayingCutscene = false;
    private Image cutsceneImage;
   
    [SerializeField]
    private CutsceneObject[] cutscene;

    [SerializeField]
    private CutsceneSoundEffects[] cutsceneSFX;

    [SerializeField]
    private float frameDelay = 3f;
    private int cutsceneIndex;
    private int frameIndex;
    private IDisposable eventTrigerAnyButton;

    [SerializeField]
    private Button skipCutsceneButton;


    //Sfx vars go here
    [Header("SFX")]
    private EventInstance cutsceneSFXInstance;
    public EventReference missingSoundEffect; // the sound effect to play if a frame is missing a sound effect



    private void Start()
    {
        if(instance != null && instance == this)
        {
            Destroy(gameObject);
        }
        
        instance = this;

        cutsceneImage = transform.GetChild(0).GetComponent<Image>();
        cutsceneImage.enabled = false;
        eventTrigerAnyButton = InputSystem.onAnyButtonPress.Call(ctrl => SkipCutscene());
        if (StoryManager.instance.playEndDayCutscene)
        {
            PlayEndGameCutscene(StoryManager.instance.cutsceneIndex);
        }
        else
        {
            PlayCutscene(StoryManager.instance.cutsceneIndex);
        }

        skipCutsceneButton.onClick.AddListener(() =>
        {
            EndCutscene();
        });

    }

    private void SkipCutscene()
    {
        if (isPlayingCutscene)
        {
            CancelInvoke();
            if(frameIndex < cutscene[cutsceneIndex].frames.Length)
            {
                NextCutScene();
            }
            else
            {
                EndCutscene();
            }
        }
      
    }
    
    public void PlayCutscene(int cutsceneIndex)
    {
        cutsceneImage.enabled = true;
        this.cutsceneIndex = cutsceneIndex;
        frameIndex = 0;
        NextCutScene();
        isPlayingCutscene = true;
    }
    private void PlayEndGameCutscene(int cutsceneIndex)
    {
        int whichEnding = 0;
        if (cutscene[cutsceneIndex].endCutSceneIndex.Length <= 0)
        {
            EndCutscene();
            return;
        }
        else if (cutscene[cutsceneIndex].endCutSceneIndex.Length > 1 && 1 < (int)StoryManager.instance.CurrentSongGrade(StoryManager.instance.GetSongIndex(cutsceneIndex) ,Difficulty.Easy))
        {

            whichEnding = 1;
        }

        if(StoryManager.instance.GetSongIndex(cutsceneIndex) == 2 && 2< (int)StoryManager.instance.GradeAverage(Difficulty.Easy))
        {
            whichEnding = 2;
            SaveManager.Instance.SetHappyEnding(true);
        }
        PlayCutscene(cutscene[cutsceneIndex].endCutSceneIndex[whichEnding]);
    }
    
    private void NextCutScene()
    {
        if(frameIndex >= cutscene[cutsceneIndex].frames.Length)
        {
            EndCutscene();
        }
        cutsceneImage.sprite = cutscene[cutsceneIndex].frames[frameIndex]; 

        if(frameIndex < cutscene[cutsceneIndex].frames.Length)
        {
            PlayCutsceneSFX();
            frameIndex++;
            Invoke(nameof(NextCutScene), frameDelay);
        }
        else
        {
            Invoke(nameof(EndCutscene), frameDelay); 
        }
    }
    public void EndCutscene()
    {
        CancelInvoke();
        isPlayingCutscene = false;
        if (StoryManager.instance.playEndDayCutscene)
        {
            StopCutsceneSFX();
            StoryManager.instance.playEndDayCutscene = false;
            SceneManager.LoadScene("StoryMode");
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }


    //handle playing, pausing and stopping the sound effects (this should probably be a seperate script(later though))
    private void PlayCutsceneSFX()
    {
        cutsceneSFXInstance = RuntimeManager.CreateInstance(GetSoundEffect());  


        cutsceneSFXInstance.start();
    }

    private void PauseCutsceneSFX()
    {

    }

    private void StopCutsceneSFX()
    {
        cutsceneSFXInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

    }

    private EventReference GetSoundEffect()
    {
        
        for (int i = 0; i < cutsceneSFX.Length; i++)
        {
            // check the soundeffects cutsceneindex
            if (cutsceneSFX[i].cutsceneNameSFX == cutscene[cutsceneIndex].GetCutScnName())
            {
                // check the soundEffects frame index 
                for (int x = 0; x < cutsceneSFX[i].frameSFXIndex.Length; x++)
                {
                    if (cutsceneSFX[i].frameSFXIndex[x] == frameIndex)
                    {
                        return cutsceneSFX[i].cutsceneSoundEffect;
                    }
                }
            }
        }

        return missingSoundEffect;

    }

}
