using UnityEngine;
using FMODUnity;


public class AudioPressFeedback : MonoBehaviour
{
    [Header("Audio")]
    public FMODUnity.EventReference SoundEvent;
    private FMOD.Studio.EventInstance soundEventInstance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        soundEventInstance = RuntimeManager.CreateInstance(SoundEvent);
    }


    public void PlayPressSoundEffect()
    {
        soundEventInstance.start();
    }

}
