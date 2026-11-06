using UnityEngine;
using FMODUnity;


public class Test_ReadingtheCurrentTImeOfASong : MonoBehaviour
{

    public FMODUnity.EventReference musicEvent;
    private FMOD.Studio.EventInstance musicEventInstance;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicEventInstance = RuntimeManager.CreateInstance(musicEvent);
        musicEventInstance.start();
    }

    // Update is called once per frame
    void Update()
    {
        musicEventInstance.getTimelinePosition(out int position); // 

        Debug.Log(position/1000f);
    }
}
