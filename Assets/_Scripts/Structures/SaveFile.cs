using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SaveFile
{
    [SerializeField]
    public Dictionary<MapIdentifier, int> highScores;

    public static SaveFile Initial()
    {
        return new()
        {
            highScores = new()
        };
    }
}
