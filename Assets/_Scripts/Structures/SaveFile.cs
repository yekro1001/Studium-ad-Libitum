using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SaveFile
{
    [SerializeField]
    public Dictionary<MapIdentifier, GradeInfo> highScoreInfo;
    public bool hasGottenHappyEnding;

    public static SaveFile Initial()
    {
        return new()
        {
            highScoreInfo = new(),
            hasGottenHappyEnding = false
        };
    }
}
