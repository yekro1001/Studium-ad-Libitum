using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System.Collections.Generic;


public class DistractionEventPlayer : MonoBehaviour
{
    private EventInstance distractionEventInstance;

    private DistractionSFXScriptable _distractionEvent;
    [SerializeField] private AnimationEvent animEvent;


    public void PlayDistractionEvent(string clipName)
    {
        _distractionEvent = Resources.Load<DistractionSFXScriptable>("SoundEffects/" + clipName); // should probably have some catch incase this doesn't find anything

        distractionEventInstance = RuntimeManager.CreateInstance(_distractionEvent.sfxEvent);

        distractionEventInstance.start();


    }


}
