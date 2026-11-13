using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialsController : MonoBehaviour
{
    [SerializeField]
    private Dictionary<float, TutorialData> timesAndTutorials; // todo get from song data? or make new level data????
    [SerializeField]
    private TutorialPanel tutorialPanel;

    private float _nextTime;

    private void Start()
    {
        timesAndTutorials = timesAndTutorials.OrderBy(pair => pair.Key).ToDictionary(pair => pair.Key, pair => pair.Value);
        tutorialPanel.onClose = MusicManager.Instance.ResumeTrack;

        if (timesAndTutorials.Count == 0)
        {
            gameObject.SetActive(false);
            return;
        }
        _nextTime = timesAndTutorials.First().Key;
    }

    private void Update()
    {
        if (MusicManager.Instance.currentTimeInSeconds >= _nextTime)
        {
            MusicManager.Instance.PauseTrack();
            tutorialPanel.ShowPopup(timesAndTutorials[_nextTime]);
            timesAndTutorials.Remove(_nextTime);
            if (timesAndTutorials.Count > 0)
            {
                _nextTime = timesAndTutorials.First().Key;
            }
            // if no more tutorials - stop wasting resources
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
