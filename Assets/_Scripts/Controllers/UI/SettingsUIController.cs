using System.Collections;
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
    private Button resetButton;
    [SerializeField]
    private GameObject resetButtonBg;
    [SerializeField]
    private float resetTimer;

    private Coroutine _resetTimerCoroutine;

    private void Start()
    {
        // assign initial values
        noteFramePositionSlider.value = SaveManager.Settings.noteFramePosition;
        noteSpeedSlider.value = SaveManager.Settings.noteSpeed;
        noteFramePositionInput.text = SaveManager.Settings.noteFramePosition.ToString();
        noteSpeedInput.text = SaveManager.Settings.noteSpeed.ToString();

        // add button listeners
        resetButton.onClick.AddListener(ResetGame);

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

    private void ResetGame()
    {
        if (_resetTimerCoroutine != null || resetTimer <= 0)
        {
            StopCoroutine(_resetTimerCoroutine);
            _resetTimerCoroutine = null;
            resetButtonBg.SetActive(false);
            resetButton.interactable = false;
            SaveManager.Instance.ResetSaveFile();
            resetButton.GetComponentInChildren<TMP_Text>().text = "File was reset";
            resetButton.GetComponentInChildren<Image>().fillAmount = 1;
            return;
        }
        _resetTimerCoroutine = StartCoroutine(ResetTimerCoroutine());
    }

    private IEnumerator ResetTimerCoroutine()
    {
        // get components
        TMP_Text tmpText = resetButton.GetComponentInChildren<TMP_Text>();
        Image image = resetButton.GetComponent<Image>();

        // preparation
        string buttonInitialText = tmpText.text;
        tmpText.text = "Press again to confirm";
        float t = 0;

        // fill image loop
        while (t < resetTimer)
        {
            image.fillAmount = t / resetTimer;
            t += Time.deltaTime;
            yield return null;
        }

        tmpText.text = buttonInitialText;
        image.fillAmount = 1;
        _resetTimerCoroutine = null;
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
