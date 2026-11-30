using System;
using UnityEngine;

[Serializable]
public struct GameSettings
{
    [Header("General Variables")]
    [Range(0, 1)]
    public float musicVolume;

    [Header("In-game Variables")]
    public float noteFramePosition;
    [Min(0)]
    public float noteSpeed;

    public static GameSettings Default()
    {
        return new()
        {
            musicVolume = 0.5f,
            noteFramePosition = -320,
            noteSpeed = 1500,
        };
    }
}
