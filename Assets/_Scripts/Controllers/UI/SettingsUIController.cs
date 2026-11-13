using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsUIController : MonoBehaviour
{
    [SerializeField]
    private Slider noteFramePositionSlider, noteSpeedSlider;
    [SerializeField]
    private TMP_InputField noteFramePositionInput, noteSpeedInput;
    [SerializeField]
    private Toggle tutorialToggle;
    [SerializeField]
    private Transform songButtonsContainer;
    [SerializeField]
    private Button songButtonPrefab;

    private void Start()
    {
        // assign initial values
        noteFramePositionSlider.value = SettingsManager.Settings.noteFramePosition;
        noteSpeedSlider.value = SettingsManager.Settings.noteSpeed;
        noteFramePositionInput.text = SettingsManager.Settings.noteFramePosition.ToString();
        noteSpeedInput.text = SettingsManager.Settings.noteSpeed.ToString();

        // add slider listeners
        noteFramePositionSlider.onValueChanged.AddListener(value =>
        {
            GameSettings settings = SettingsManager.Settings;
            settings.noteFramePosition = value;
            SettingsManager.Instance.UpdateSettings(settings);
            noteFramePositionInput.text = value.ToString();
        });
        noteSpeedSlider.onValueChanged.AddListener(value =>
        {
            GameSettings settings = SettingsManager.Settings;
            settings.noteSpeed = value;
            SettingsManager.Instance.UpdateSettings(settings);
            noteSpeedInput.text = value.ToString();
        });

        // add input listeners
        noteFramePositionInput.onEndEdit.AddListener(value =>
        {
            if (float.TryParse(value, out float result))
            {
                result = Mathf.Clamp(result, noteFramePositionSlider.minValue, noteFramePositionSlider.maxValue);
                GameSettings settings = SettingsManager.Settings;
                settings.noteFramePosition = result;
                SettingsManager.Instance.UpdateSettings(settings);
                noteFramePositionSlider.value = result;
            }
            else
            {
                noteFramePositionInput.text = SettingsManager.Settings.noteFramePosition.ToString();
            }
        });
        noteSpeedInput.onEndEdit.AddListener(value =>
        {
            if (float.TryParse(value, out float result))
            {
                result = Mathf.Clamp(result, noteSpeedSlider.minValue, noteSpeedSlider.maxValue);
                GameSettings settings = SettingsManager.Settings;
                settings.noteSpeed = result;
                SettingsManager.Instance.UpdateSettings(settings);
                noteSpeedSlider.value = result;
            }
            else
            {
                noteSpeedInput.text = SettingsManager.Settings.noteSpeed.ToString();
            }
        });

        // add toggle listeners
        tutorialToggle.onValueChanged.AddListener(value => // todo when song overview is done, enable/disable toggle if song has tutorial
        {
            if (value)
            {
                PlayerPrefs.SetInt("includeTutorials", 1);
            }
            else
            {
                PlayerPrefs.DeleteKey("includeTutorials");
            }
        });
        // reftesh toggle container because ANNOYING SPACING LAG
        LayoutRebuilder.ForceRebuildLayoutImmediate(tutorialToggle.GetComponent<RectTransform>());

        // add song buttons
        foreach (SongScriptable song in Resources.LoadAll<SongScriptable>("Songs"))
        {
            Button button = Instantiate(songButtonPrefab, songButtonsContainer);
            button.GetComponentInChildren<TMP_Text>().text = $"{song.songArtist} - {song.songName} ({song.mapDifficulty})";
            button.onClick.AddListener(() =>
            {
                PlayerPrefs.SetString("selectedSong", song.name);
                SceneManager.LoadScene("Game");
            });
        }
    }

    public void ResetSettings()
    {
        GameSettings defaultSettings = GameSettings.Default();
        noteFramePositionSlider.value = defaultSettings.noteFramePosition;
        noteSpeedSlider.value = defaultSettings.noteSpeed;
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
