using System;
using System.ComponentModel;

[Serializable]
[TypeConverter(typeof(MapIdentifierConverter))]
public struct MapIdentifier
{
    public string songName;
    public Difficulty mapDifficulty;

    public static bool operator ==(MapIdentifier m1, MapIdentifier m2)
    {
        return m1.songName == m2.songName && m1.mapDifficulty == m2.mapDifficulty;
    }

    public static bool operator !=(MapIdentifier m1, MapIdentifier m2)
    {
        return !(m1 == m2);
    }

    public override readonly string ToString()
    {
        return $"{songName},{(int)mapDifficulty}";
    }

    public override readonly bool Equals(object obj)
    {
        return obj is MapIdentifier identifier && this == identifier;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(songName, mapDifficulty);
    }
}
