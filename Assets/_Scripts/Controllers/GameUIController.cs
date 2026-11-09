using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("Live Game UI")]
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private TMP_Text scoreText, comboText, maxComboText;
    [SerializeField]
    private Slider focusBar;
    [SerializeField]
    private Button endGameButton;
    [Header("End Game UI")]
    [SerializeField]
    private Button leaveButton;
    [SerializeField]
    private GameObject endGamePanel, graphPanel;
    [SerializeField]
    private TMP_Text finalScoreText;
    [SerializeField]
    private GameObject graphPointPrefab, graphMissSeparatorPrefab;
    [Header("Values")]
    [SerializeField]
    private Dictionary<TimingType, Color> pointColors; // todo get from note tracks controller? (when feedback is added)
    private void Start()
    {
        endGamePanel.SetActive(false);

        endGameButton.onClick.AddListener(() =>
        {
            InitiateEndGameSequence();
        });
        leaveButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Settings"); // todo change scene to main menu or parametrize
        });

        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {gameController.Score}";
        comboText.text = $"C: {gameController.Combo}";
        maxComboText.text = $"MC: {gameController.MaxCombo}";
        focusBar.value = gameController.FocusLevel;
    }

    public void InitiateEndGameSequence()
    {
        float maxTime = MusicManager.Instance.currentTimeInSeconds; // todo change to total time of the song
        MusicManager.Instance.StopTrack();

        finalScoreText.text = $"Final Score: {gameController.Score}";
        endGamePanel.SetActive(true);
        StartCoroutine(DrawGraph(maxTime, gameController.MaxDelay));
    }

    private IEnumerator DrawGraph(float maxTime, float maxDelay)
    {
        foreach (Vector2 point in gameController.PressLogs)
        {
            if (Mathf.Abs(point.y) > maxDelay)
            {
                GameObject missSeparator = Instantiate(graphMissSeparatorPrefab, graphPanel.transform);
                float relativeTime = Mathf.InverseLerp(0, maxTime, point.x);
                missSeparator.GetComponent<RectTransform>().anchorMin = new(relativeTime, 0);
                missSeparator.GetComponent<RectTransform>().anchorMax = new(relativeTime, 1);
            }
            else
            {
                GameObject graphPoint = Instantiate(graphPointPrefab, graphPanel.transform);
                float relativeTime = Mathf.InverseLerp(0, maxTime, point.x);
                float relativeDelay = Mathf.InverseLerp(-maxDelay, maxDelay, point.y);
                Vector2 relativePosition = new(relativeTime, relativeDelay);
                graphPoint.GetComponent<RectTransform>().SetAnchors(relativePosition);
                foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in gameController.TimingTimesAndPoints)
                {
                    if (Mathf.Abs(point.y) <= pair.Value.maxDelay)
                    {
                        graphPoint.GetComponent<Image>().color = pointColors[pair.Key];
                        break;
                    }
                }
            }
            yield return null;
        }
    }
}
