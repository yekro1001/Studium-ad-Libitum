using UnityEngine;

public static class ColorConvertor
{
    public static Color ToTextColor(Color bgColor)
    {
        Color.RGBToHSV(bgColor, out float h, out float s, out float v);
        bool isLightBackground = v > 0.5f;
        float targetValue = isLightBackground ? Mathf.Clamp(v - 0.65f, 0.05f, 0.2f) : Mathf.Clamp(v + 0.65f, 0.8f, 1.0f);
        float targetSaturation = isLightBackground ? Mathf.Clamp01(s + 0.2f) : Mathf.Clamp01(s * 0.7f);
        return Color.HSVToRGB(h, targetSaturation, targetValue);
    }
}