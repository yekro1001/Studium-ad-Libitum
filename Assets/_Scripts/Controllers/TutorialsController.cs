using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialsController : MonoBehaviour
{
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private PCKeybindsController pcKeybindsController;
    [SerializeField]
    private TutorialPanel tutorialPanel;

    private Dictionary<float, TutorialData> _timesAndTutorials = new();

    private float _nextTime;

    private void Start()
    {
        if (PlayerPrefs.HasKey("includeTutorials"))
        {
            _timesAndTutorials = new(gameController.Song.timesAndTutorials);
            PlayerPrefs.DeleteKey("includeTutorials");
        }

        if (_timesAndTutorials.Count == 0)
        {
            gameObject.SetActive(false);
            return;
        }

        // todo assign times and tutorials
        _timesAndTutorials = _timesAndTutorials.OrderBy(pair => pair.Key).ToDictionary(pair => pair.Key, pair => pair.Value);
        tutorialPanel.onClose += pcKeybindsController.EnableKeybinds;
        tutorialPanel.onClose += MusicManager.Instance.ResumeTrack;
        _nextTime = _timesAndTutorials.First().Key;
    }

    private void Update()
    {
        if (MusicManager.Instance.currentTimeInSeconds >= _nextTime)
        {
            MusicManager.Instance.PauseTrack();
            pcKeybindsController.DisableKeybinds();
            tutorialPanel.ShowPopup(_timesAndTutorials[_nextTime]);
            _timesAndTutorials.Remove(_nextTime);
            if (_timesAndTutorials.Count > 0)
            {
                _nextTime = _timesAndTutorials.First().Key;
            }
            // if no more tutorials - stop wasting resources
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
