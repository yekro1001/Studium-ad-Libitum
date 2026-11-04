using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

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

    private void Start()
    {
        fileName = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(fileName))
        {
            File.Create(fileName).Dispose();
            ResetSaveFile();
        }
        else
        {
            SaveFile saveFile = LoadSaveFile();
            ApplySaveFile(saveFile);
        }
        ApplySettings();
    }

    private void OnApplicationQuit()
    {
        SaveFile saveFile = CreateSaveFile();
        SaveSettings();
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
            Debug.LogError($"Save file is corrupted, resetting... (details: {e.Message})");
            ResetSaveFile();
        }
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

    public void ResetSaveFile()
    {
        SaveFile saveFile = new();
        SaveSaveFile(saveFile);
        ApplySaveFile(saveFile);
    }
}
