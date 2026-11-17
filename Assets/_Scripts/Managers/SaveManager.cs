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
    public string FilePath => Path.Combine(Application.persistentDataPath, fileName);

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
#if !UNITY_WEBGL
        await XasuTracker.Instance.Init();

        // log game open
        _ = CompletableTracker.Instance.Initialized($"{Application.productName.Replace(" ","_")}", CompletableTracker.CompletableType.Game);

        // start logging scene changes
        SceneManager.sceneLoaded += (scene, mode) => AccessibleTracker.Instance.Accessed(scene.name, AccessibleTracker.AccessibleType.Screen);
#endif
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
#if !UNITY_WEBGL
        // todo log progression
        _ = CompletableTracker.Instance.Completed($"{Application.productName.Replace(" ","_")}", CompletableTracker.CompletableType.Game);
#endif
        Progress<float> progress = new();
        progress.ProgressChanged += (_, p) => Debug.Log("Finalization progress: " + p);
#if !UNITY_WEBGL
        await XasuTracker.Instance.Finalize(progress);
#endif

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
}
