using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Xasu;
using Xasu.HighLevel;

public class SaveManager : MonoBehaviour
{
    [SerializeField]
    private string fileName = "save.json";
    [SerializeField]
    private bool enableXasu;
    [SerializeField]
    private string identifierPlaceholder = "com.quiet-quokkas.studiom-ad-libitum"; // because identifier is null in web build

    public string FilePath => Path.Combine(Application.persistentDataPath, fileName);
    public bool XasuEnabled => enableXasu;
    public string IdentifierPlaceholder => identifierPlaceholder;

    private static readonly JsonSerializerSettings _settings = new() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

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
    }

    private async void Start()
    {
        if (enableXasu)
        {
            await XasuTracker.Instance.Init();

            // log game open
            _ = CompletableTracker.Instance.Initialized($"{Application.productName.Replace(" ", "_")}", CompletableTracker.CompletableType.Game).WithContextExtension("http://activitystrea.ms/device", SystemInfo.deviceType);

            // start logging scene changes
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        fileName = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(fileName))
        {
            File.Create(fileName).Dispose();
            ResetSaveFile();
        }
        else
        {
            try
            {
                // check for corruption
                SaveFile saveFile = LoadSaveFile();
            }
            catch (Exception e)
            {
                Debug.LogError($"Could not load save file, resetting... (details: {e.Message})");
                ResetSaveFile();
            }
        }
    }

    private async void OnApplicationQuit()
    {
        // log game quit
        if (enableXasu)
        {
            // todo log story progression (probably in %)
            _ = CompletableTracker.Instance.Completed($"{Application.productName.Replace(" ","_")}", CompletableTracker.CompletableType.Game);
        
            Progress<float> progress = new();
            progress.ProgressChanged += (_, p) => Debug.Log("Finalization progress: " + p);

            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        SaveFile saveFile = CreateSaveFile();
        SaveSaveFile(saveFile);
    }

    private void SaveSaveFile(SaveFile saveFile)
    {
        string json = JsonConvert.SerializeObject(saveFile, Formatting.Indented, _settings);
        File.WriteAllText(FilePath, json);
    }

    public SaveFile LoadSaveFile()
    {
        string json = File.ReadAllText(FilePath);
        return JsonConvert.DeserializeObject<SaveFile>(json);
    }

    private SaveFile CreateSaveFile()
    {
        SaveFile saveFile = new()
        {
            // todo
        };
        return saveFile;
    }

    private void ApplySaveFile(SaveFile saveFile)
    {
        try // check if save file is applicable (can be conflicts with older versions)
        {
            // todo
        }
        catch (Exception e)
        {
            Debug.LogError($"Could not apply save file, resetting... (details: {e.Message})");
            ResetSaveFile();
        }
    }

    public void ResetSaveFile()
    {
        SaveFile saveFile = new();
        SaveSaveFile(saveFile);
        ApplySaveFile(saveFile);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AccessibleTracker.Instance.Accessed(scene.name.Replace(" ", "_"), AccessibleTracker.AccessibleType.Screen);
    }
}
