using System;
using UnityEngine;

[Serializable]
public struct GameSettings
{
    [Header("General Variables")]
    [Range(0, 1)]
    public float musicVolume;

    [Header("In-game Variables")]
    [Range(-1080, 1080)]
    public float noteFramePosition;
    [Min(0)]
    public float noteSpeed;
    //[Min(0)]
    //public float spawnDistance;
    //[Min(0)]
    //public float despawnDistance;

    public static GameSettings Default()
    {
        return new()
        {
            musicVolume = 0.5f,
            noteFramePosition = -600,
            noteSpeed = 1000,
            //spawnDistance = 1920,
            //despawnDistance = 500,
        };
    }
}
