using FMODUnity;
using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    class TimelineInfo
    {
        public FMOD.StringWrapper LastMarker = new FMOD.StringWrapper();
    }




    [Header("MusicEvent")]
    public FMODUnity.EventReference musicEvent;
    private FMOD.Studio.EventInstance musicEventInstance;

    [Header("EventVariables")]
    public float currentTimeInSeconds;

    [Range(0, 1)] public float fadeParameterValue = 0.8f; //Should be 0.8 by default, but can be changed in the inspector if needed
    private FMOD.Studio.PARAMETER_ID fadeParameterId;

    private TimelineInfo timelineInfo;
    private GCHandle timelineHandle;
    private FMOD.Studio.EVENT_CALLBACK beatCallback;


    [Header("PlayVariables")]
    private bool playingMusic = false;

    public bool isPaused = false;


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
        timelineInfo = new TimelineInfo();


        //Get the parameter ID for the fade parameter (every music event should have a Fade parameter if they don't inform the relevant person)
        FMOD.Studio.EventDescription musicEventDescription;
        musicEventInstance.getDescription(out musicEventDescription);
        FMOD.Studio.PARAMETER_DESCRIPTION fadeParameterDescription;
        musicEventDescription.getParameterDescriptionByName("Fade", out fadeParameterDescription);
        fadeParameterId = fadeParameterDescription.id;
        musicEventInstance.setParameterByID(fadeParameterId, fadeParameterValue); // set the fade parameter to the value specified in the inspector
        


        beatCallback = new FMOD.Studio.EVENT_CALLBACK(BeatEventCallback);

        timelineHandle = GCHandle.Alloc(timelineInfo);
        // Pass the object through the userdata of the instance
        musicEventInstance.setUserData(GCHandle.ToIntPtr(timelineHandle));

        musicEventInstance.setCallback(beatCallback, FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_BEAT | FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_MARKER);



    }

    private void Update()
    {


            if (HasTrackEnded())
        {
            Debug.Log("Track has ended");
        }


        //Get the current time of the music event in seconds
        musicEventInstance.getTimelinePosition(out int currentTimeInMilliseconds);
        currentTimeInSeconds = (float)currentTimeInMilliseconds / 1000f;
    }


    //This function is used to play a new track, it will stop the current track and start the new one
    public void PlayTrack(EventReference Song)
    {
        Debug.Log("Playing new track: " + Song);
        StopTrack();
        ChangeTrack(Song);
        StartTrack();
    }

    //This function is used to change the current track to a new one
    private void ChangeTrack(EventReference newSong)
    {
        musicEvent = newSong;
        musicEventInstance = RuntimeManager.CreateInstance(musicEvent);


        timelineHandle = GCHandle.Alloc(timelineInfo);
        // Pass the object through the userdata of the instance
        musicEventInstance.setUserData(GCHandle.ToIntPtr(timelineHandle));

        musicEventInstance.setCallback(beatCallback, FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_BEAT | FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_MARKER);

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



    public void PauseTrack()
    {
        if (playingMusic)
        {
            musicEventInstance.setPaused(true);
            playingMusic = false;
        }
    }

    public void ResumeTrack()
    {
        if (!playingMusic)
        {
            musicEventInstance.setPaused(false);
            playingMusic = true;
        }
    }


    public void MuteTrack(float duration)
    {
        if (playingMusic)
        {
            musicEventInstance.setVolume(0f);
        }
    }
    public void UnmuteTrack()
    {
        if (playingMusic)
        {
            musicEventInstance.setVolume(1f);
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


    public bool HasTrackEnded()
    {
        return timelineInfo.LastMarker == "End";
    }

    public void ResetMarker()
    {
        timelineInfo.LastMarker = new();
    }

    //This is the callback function that will be called when a beat or marker is hit in the music event (Taken fresh from the Fmod Unity api)
    [AOT.MonoPInvokeCallback(typeof(FMOD.Studio.EVENT_CALLBACK))]
    static FMOD.RESULT BeatEventCallback(FMOD.Studio.EVENT_CALLBACK_TYPE type, IntPtr instancePtr, IntPtr parameterPtr)
    {
        FMOD.Studio.EventInstance instance = new FMOD.Studio.EventInstance(instancePtr);

        // Retrieve the user data
        IntPtr timelineInfoPtr;
        FMOD.RESULT result = instance.getUserData(out timelineInfoPtr);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("Timeline Callback error: " + result);
        }
        else if (timelineInfoPtr != IntPtr.Zero)
        {
            // Get the object to store beat and marker details
            GCHandle timelineHandle = GCHandle.FromIntPtr(timelineInfoPtr);
            TimelineInfo timelineInfo = (TimelineInfo)timelineHandle.Target;

            switch (type)
            {
                case FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_MARKER:
                    {
                        var parameter = (FMOD.Studio.TIMELINE_MARKER_PROPERTIES)Marshal.PtrToStructure(parameterPtr, typeof(FMOD.Studio.TIMELINE_MARKER_PROPERTIES));
                        timelineInfo.LastMarker = parameter.name;

                        break;
                    }
                case FMOD.Studio.EVENT_CALLBACK_TYPE.DESTROYED:
                    {
                        // Now the event has been destroyed, unpin the timeline memory so it can be garbage collected
                        timelineHandle.Free();
                        break;
                    }
            }
        }
        return FMOD.RESULT.OK;
    }



    private void OnDestroy()
    {
        musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicEventInstance.release(); 
    }

}
