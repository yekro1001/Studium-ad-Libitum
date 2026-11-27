using FMOD.Studio;
using FMODUnity;
using System;
using System.Reflection;
using System.Xml.Serialization;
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

        PlayCutscene(StoryManager.instance.cutsceneIndex);

        skipCutsceneButton.onClick.AddListener(() =>
        {
            Debug.Log("hello from button");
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
    
    private void NextCutScene()
    {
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
        SceneManager.LoadScene("Game");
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
