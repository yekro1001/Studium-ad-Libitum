using System;

[Serializable]
public struct GameSettings
{
    public float noteFramePosition;
    public float noteSpeed;
    public float spawnDistance;

    public GameSettings Default()
    {
        return new()
        {
            noteFramePosition = -600,
            noteSpeed = 500,
            spawnDistance = 1920,
        };
    }
}
