using System;
using UnityEngine;

[Serializable]
public struct Note
{
    [Min(0)]
    public int track;
    [Min(0)]
    public float time;
    public NoteType type;

    public static bool operator ==(Note n1, Note n2)
    {
        return n1.time == n2.time && n1.track == n2.track && n1.type == n2.type;
    }

    public static bool operator !=(Note n1, Note n2)
    {
        return !(n1 == n2);
    }

    public override readonly bool Equals(object obj)
    {
        return obj is Note note && this == note;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(time, track, type);
    }
}
