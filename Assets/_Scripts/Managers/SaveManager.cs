using Newtonsoft.Json;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Xasu;
using Xasu.HighLevel;

public class SaveManager : MonoBehaviour
{
    [SerializeField]
    private bool enableXasu;
    [SerializeField]
    private string identifierPlaceholder = "com.quiet-quokkas.studiom-ad-libitum"; // because identifier is null in web build

    private SaveFile _save;
    private GameSettings _settings;

    public bool XasuEnabled => enableXasu;
    public string IdentifierPlaceholder => identifierPlaceholder;
    public static SaveFile Save => _instance._save;
    public static GameSettings Settings => _instance._settings;

    private static readonly JsonSerializerSettings _serializerSettings = new() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

    private static SaveManager _instance;
    public static SaveManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        // get settings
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

        // get save file
        string saveFileString = PlayerPrefs.GetString("save", null);
        if (!string.IsNullOrEmpty(saveFileString))
        {
            try
            {
                _save = JsonConvert.DeserializeObject<SaveFile>(saveFileString);
            }
            catch
            {
                Debug.LogWarning("Save is corrupted. Resetting...");
                _save = SaveFile.Initial();
            }
        }
        else
        {
            _save = SaveFile.Initial();
        }
    }

    public void UpdateSave(Func<SaveFile, SaveFile> updateFunc)
    {
        _save = updateFunc(_save);
    }

    public void UpdateSettings(Func<GameSettings, GameSettings> updateFunc)
    {
        _settings = updateFunc(_settings);
    }

    private async void Start()
    {
        if (enableXasu)
        {
            await XasuTracker.Instance.Init();

            // log game open
            _ = CompletableTracker.Instance.Initialized($"{Application.productName.Replace(" ", "_")}", CompletableTracker.CompletableType.Game).WithContextExtension("http://activitystrea.ms/device", SystemInfo.deviceType);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnApplicationQuit()
    {
        // log game quit
        if (enableXasu)
        {
            // todo log story progression (probably in %)
            _ = CompletableTracker.Instance.Completed($"{Application.productName.Replace(" ", "_")}", CompletableTracker.CompletableType.Game);

            Progress<float> progress = new();
            progress.ProgressChanged += (_, p) => Debug.Log("Finalization progress: " + p);
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SaveEverything();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            SaveEverything();
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveEverything();
        }
    }

    private void SaveEverything()
    {
        PlayerPrefs.SetString("settings", JsonConvert.SerializeObject(_settings));
        PlayerPrefs.SetString("save", JsonConvert.SerializeObject(_save));
        PlayerPrefs.Save();
    }

    public void ResetSaveFile()
    {
        _save = SaveFile.Initial();
    }

    public void ResetSettings()
    {
        _settings = GameSettings.Default();
    }

    public void SetHappyEnding(bool value)
    {
        _save.hasGottenHappyEnding = value;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // start logging scene changes
        if (enableXasu)
        {
            AccessibleTracker.Instance.Accessed(scene.name.Replace(" ", "_"), AccessibleTracker.AccessibleType.Screen);
        }

        // enable save checkpoints if web build
#if UNITY_WEBGL
        SaveEverything();
#endif
    }
}
