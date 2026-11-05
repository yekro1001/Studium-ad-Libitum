using Newtonsoft.Json;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    private GameSettings _settings;
    public static GameSettings Settings => _instance._settings;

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

        string settingsString = PlayerPrefs.GetString("settings", null);
        if (!string.IsNullOrEmpty(settingsString))
        {
            try
            {
                _settings = JsonConvert.DeserializeObject<GameSettings>(settingsString);
            }
            catch
            {
                Debug.LogWarning("Settings are corrupted. Resetting...");
                _settings = GameSettings.Default();
            }
        }
        else
        {
            _settings = GameSettings.Default();
        }
    }

    private void Start()
    {
        _settings = GameSettings.Default(); // todo remove when settings menu is made
        // todo write settings that have to be written immediately (e.g. music volume)
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetString("settings", JsonConvert.SerializeObject(_settings));
    }
}
