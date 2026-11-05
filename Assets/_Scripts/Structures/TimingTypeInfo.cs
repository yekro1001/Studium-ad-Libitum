using System;
using UnityEngine;

[Serializable]
public struct TimingTypeInfo
{
    [Min(0)]
    public float maxDelay;
    [Min(0)]
    public int points;
    [Range(0, 100)]
    public float percentage;
    [Range(0, 1)]
    public float focusLevelGrowth;
}
