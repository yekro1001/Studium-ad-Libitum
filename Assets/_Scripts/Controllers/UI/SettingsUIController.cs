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

    private void Start()
    {
        // assign initial values
        noteFramePositionSlider.value = SaveManager.Settings.noteFramePosition;
        noteSpeedSlider.value = SaveManager.Settings.noteSpeed;
        noteFramePositionInput.text = SaveManager.Settings.noteFramePosition.ToString();
        noteSpeedInput.text = SaveManager.Settings.noteSpeed.ToString();

        // add slider listeners
        noteFramePositionSlider.onValueChanged.AddListener(value =>
        {
            SaveManager.Instance.UpdateSettings(settings =>
            {
                settings.noteFramePosition = value;
                return settings;
            });
            noteFramePositionInput.text = value.ToString();
        });
        noteSpeedSlider.onValueChanged.AddListener(value =>
        {
            SaveManager.Instance.UpdateSettings(settings =>
            {
                settings.noteSpeed = value;
                return settings;
            });
            noteSpeedInput.text = value.ToString();
        });

        // add input listeners
        noteFramePositionInput.onEndEdit.AddListener(value =>
        {
            if (float.TryParse(value, out float result))
            {
                result = Mathf.Clamp(result, noteFramePositionSlider.minValue, noteFramePositionSlider.maxValue);
                SaveManager.Instance.UpdateSettings(settings =>
                {
                    settings.noteFramePosition = result;
                    return settings;
                });
                noteFramePositionSlider.value = result;
            }
            else
            {
                noteFramePositionInput.text = SaveManager.Settings.noteFramePosition.ToString();
            }
        });
        noteSpeedInput.onEndEdit.AddListener(value =>
        {
            if (float.TryParse(value, out float result))
            {
                result = Mathf.Clamp(result, noteSpeedSlider.minValue, noteSpeedSlider.maxValue);
                SaveManager.Instance.UpdateSettings(settings =>
                {
                    settings.noteSpeed = result;
                    return settings;
                });
                noteSpeedSlider.value = result;
            }
            else
            {
                noteSpeedInput.text = SaveManager.Settings.noteSpeed.ToString();
            }
        });
    }

    public void ResetSettings()
    {
        GameSettings defaultSettings = GameSettings.Default();
        noteFramePositionSlider.value = defaultSettings.noteFramePosition;
        noteSpeedSlider.value = defaultSettings.noteSpeed;
    }

    public void ResetGame(Button button)
    {
        button.interactable = false;
        SaveManager.Instance.ResetSaveFile();
        button.GetComponentInChildren<TMP_Text>().color = Color.black;
        button.GetComponentInChildren<TMP_Text>().text = "File was reset";
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
