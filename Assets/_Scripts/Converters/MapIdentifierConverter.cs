using System;
using System.ComponentModel;
using System.Globalization;

public class MapIdentifierConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        if (value is string str)
        {
            string[] parts = str.Split(',');
            if (parts.Length == 2 && int.TryParse(parts[1], out int diff))
            {
                return new MapIdentifier()
                {
                    songName = parts[0],
                    mapDifficulty = (Difficulty)diff
                };
            }
        }
        return base.ConvertFrom(context, culture, value);
    }
}