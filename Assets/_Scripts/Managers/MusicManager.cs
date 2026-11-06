using UnityEngine;
using FMODUnity;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using System.Collections;
using UnityEngine.Rendering;

public class MusicManager : MonoBehaviour
{
    [Header("MusicEvent")]
    public FMODUnity.EventReference musicEvent;
    private FMOD.Studio.EventInstance musicEventInstance;

    [Header("EventVariables")]
    public float currentTimeInSeconds;

    [Range(0, 1)] public float fadeParameterValue = 0.8f; //Should be 0.8 by default, but can be changed in the inspector if needed
    FMOD.Studio.PARAMETER_ID fadeParameterId;


    [Header("PlayVariables")]
    private bool playingMusic = false;


    [Header("Corutines")]
    private IEnumerator fadeIn;
    private IEnumerator fadeOut;

    private static MusicManager _instance;
    public static MusicManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {





        //Get the parameter ID for the fade parameter (every music event should have a Fade parameter if they don't inform the relevant person)
        FMOD.Studio.EventDescription musicEventDescription;
        musicEventInstance.getDescription(out musicEventDescription);
        FMOD.Studio.PARAMETER_DESCRIPTION fadeParameterDescription;
        musicEventDescription.getParameterDescriptionByName("Fade", out fadeParameterDescription);
        fadeParameterId = fadeParameterDescription.id;
        musicEventInstance.setParameterByID(fadeParameterId, fadeParameterValue); // set the fade parameter to the value specified in the inspector

    }

    private void Update()
    {
        //Get the current time of the music event in seconds
        musicEventInstance.getTimelinePosition(out int currentTimeInMilliseconds);
        currentTimeInSeconds = (float)currentTimeInMilliseconds / 1000f;
        Debug.Log("Current time in seconds: " + currentTimeInSeconds); //temp remove when done testing)
    }


    //This function is used to play a new track, it will stop the current track and start the new one
    public void PlayTrack(FMODUnity.EventReference Song)
    {
        Debug.Log("Playing new track: " + Song);
        StopTrack();
        ChangeTrack(Song);
        StartTrack();
    }

    //This function is used to change the current track to a new one
    private void ChangeTrack(FMODUnity.EventReference newSong)
    {
        musicEvent = newSong;
        musicEventInstance = RuntimeManager.CreateInstance(musicEvent);
    }

    //This function is used to start the current track
    private void StartTrack()
    {
        if (!playingMusic)
        {
            musicEventInstance.start();
            playingMusic = true;
        }

    }

    //This function is used to stop the current track
    public void StopTrack()
    {
        if (playingMusic)
        {
            musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            playingMusic = false;
        }
    }


    //this function is used to fade in the current track over a specified time, it will start the fade in coroutine
    public void FadeInTrackStart(float time, float targetValue)
    {
        fadeIn = FadeInTrack(time, targetValue);
        StartCoroutine(fadeIn);
    }
    private IEnumerator FadeInTrack(float time, float targetValue)
    {
        
        for (float t = 0; t <= time; t += Time.deltaTime)
        {
            float newValue = Mathf.Lerp(0, targetValue + 0.1f, t / time);
            fadeParameterValue = newValue;
            musicEventInstance.setParameterByID(fadeParameterId, fadeParameterValue);
            

            if(fadeParameterValue >= targetValue)
            {
                StopCoroutine(fadeIn);
            }


            yield return null;
        }


        yield return null;
    }

    //this function is used to fade out the current track over a specified time, it will start the fade out coroutine
    public void FadeOutTrackStart(float time)
    {
        float currentParamValue = fadeParameterValue;
        Debug.Log("current param value: " + currentParamValue);
        fadeOut = FadeOutTrack(time, currentParamValue);
        StartCoroutine(fadeOut);
    }
    private IEnumerator FadeOutTrack(float time, float currentParamValue)
    {
        Debug.Log("started fading out"); //temp remove when done testing
        for (float t = 1; t >= 0; t += Time.deltaTime)
        {
            float newValue = Mathf.Lerp(currentParamValue, 0f, t / time);
            fadeParameterValue = newValue;
            musicEventInstance.setParameterByID(fadeParameterId, fadeParameterValue);



            if(fadeParameterValue <= 0)
            {
                Debug.Log("stopped fading out");
                StopCoroutine(fadeOut);
            }

            yield return null;
        }

        yield return null;

    }



    private void OnDestroy()
    {
        musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicEventInstance.release(); 
    }

}
