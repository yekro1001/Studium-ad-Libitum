using UnityEngine;
using FMODUnity;
using Unity.Collections.Tests.CoreCLR.TestJobs;

public class MusicManager : MonoBehaviour
{
    [Header("MusicEvent")]
    public FMODUnity.EventReference musicEvent;
    private FMOD.Studio.EventInstance musicEventInstance;

    [Header("EventVariables")]
    public int currentTimeInSeconds;




    [Header("PlayVariables")]
    public bool playMusic = false;
    private bool playingMusic = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicEventInstance = RuntimeManager.CreateInstance(musicEvent);
    }

    // Update is called once per frame
    void Update()
    {
        if(playMusic)
        {
            StartTrack();

            musicEventInstance.getTimelinePosition(out int position); // 
            currentTimeInSeconds = position / 1000;
        }
    }




    public void StartTrack()
    {
        if(!playingMusic)
        {
            musicEventInstance.start();
            playingMusic = true;
        }

    }



    private void OnDestroy()
    {
        musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicEventInstance.release();
    }

}
