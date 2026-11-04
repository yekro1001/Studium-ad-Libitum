using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    private static SettingsManager _instance;
    public static SettingsManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void ApplySettings()
    {
        // todo get from player prefs
        // todo write to settings manager
    }

    private void SaveSettings()
    {
        // todo get from settings manager
        // todo write json to player prefs
    }
}
