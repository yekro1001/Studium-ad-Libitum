using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Xasu.HighLevel;
using Random = UnityEngine.Random;

[RequireComponent(typeof(PlayableDirector))]
public class GameUIController : MonoBehaviour
{
    [Header("Live Game UI")]
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private TMP_Text scoreText, comboText, maxComboText, scoreScaleText;
    [SerializeField]
    private Slider focusBar;
    [SerializeField]
    private Button endGameButton;
    [Header("End Game UI")]
    [SerializeField]
    private Button leaveButton, retryButton;
    [SerializeField]
    private GameObject endGamePanel, graphPanel;
    [SerializeField]
    private TMP_Text resultText, finalScoreText, greatText, goodText, okayText, missText, distractionText;
    [SerializeField]
    private GameObject graphPointPrefab, graphMissSeparatorPrefab;
    [Header("Values")]
    [SerializeField]
    private Dictionary<TimingType, Color> pointColors;
    [SerializeField]
    private Color missColor;
    [SerializeField]
    private PlayableAsset[] distractionCutscenes;
    [SerializeField]
    TMP_Text Missed, Okay, Good, Great;


    [Header("Shader")]
    [SerializeField]
    private Material screenBorderMaterial;


    private PlayableDirector _director;
    private int _great, _good, _okay, _miss, _distraction;

    private void Awake()
    {
        _director = GetComponent<PlayableDirector>();
    }

    private void Start()
    {
        endGamePanel.SetActive(false);

        endGameButton.onClick.AddListener(() =>
        {
            resultText.text = "Ended early";
            InitiateEndGameSequence();

            // log song non-completion
            if (SaveManager.Instance.XasuEnabled)
            {
                CompletableTracker.Instance.Completed(gameController.Song.name.Replace(" ", "_"), CompletableTracker.CompletableType.Level).WithScoreRaw(gameController.Score).WithCompletion(false).WithResultExtensions(new()
                {
                    { $"https://{SaveManager.Instance.IdentifierPlaceholder}/maxCombo", gameController.MaxCombo },
                    { $"https://{SaveManager.Instance.IdentifierPlaceholder}/accuracy", gameController.Accuracy },
                });
            }
        });

        if (StoryManager.instance.inStoryMode)
        {
            leaveButton.GetComponentInChildren<TextMeshProUGUI>().text = "Next Song";
        }

        leaveButton.onClick.AddListener(() =>
        {
            if (StoryManager.instance.inStoryMode)
            {
                StoryManager.instance.NextScene();
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        });

        retryButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetString("selectedSong", gameController.Song.name);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });

        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {gameController.Score}";
        comboText.text = $"C: {gameController.Combo}";
        maxComboText.text = $"MC: {gameController.MaxCombo}";
        focusBar.value = gameController.FocusLevel;
        screenBorderMaterial.SetFloat("_BorderStrength", 14 * focusBar.value);
        scoreScaleText.text = $"x{gameController.ScoreScale:0.##}";
    }

    public void InitiateEndGameSequence()
    {
        float maxTime = MusicManager.Instance.currentTimeInSeconds; // todo change to total time of the song (mb)
        MusicManager.Instance.StopTrack();

        finalScoreText.text = $"Final Score: {gameController.Score}";
        endGamePanel.SetActive(true);
        StartCoroutine(DrawGraph(maxTime, gameController.MaxDelay));
    }

    //public void PlayDistractionCutscene()
    //{
    //    _director.playableAsset = distractionCutscenes[Random.Range(0, distractionCutscenes.Length)];
    //    _director.Play();
    //}

    private IEnumerator DrawGraph(float maxTime, float maxDelay)
    {
        foreach (Tuple<Note, float> noteLogs in gameController.PressLogs)
        {
            if (Mathf.Abs(noteLogs.Item2) > maxDelay)
            {
                GameObject missSeparator = Instantiate(graphMissSeparatorPrefab, graphPanel.transform);
                float relativeTime = Mathf.InverseLerp(0, maxTime, noteLogs.Item1.time);
                missSeparator.GetComponent<RectTransform>().anchorMin = new(relativeTime, 0);
                missSeparator.GetComponent<RectTransform>().anchorMax = new(relativeTime, 1);
                missSeparator.GetComponent<Image>().color = missColor;
                _miss++;
                missText.text = $"Miss: {_miss}";
            }
            else
            {
                GameObject graphPoint = Instantiate(graphPointPrefab, graphPanel.transform);
                float relativeTime = Mathf.InverseLerp(0, maxTime, noteLogs.Item1.time);
                float relativeDelay = Mathf.InverseLerp(-maxDelay, maxDelay, noteLogs.Item2);
                Vector2 relativePosition = new(relativeTime, relativeDelay);
                graphPoint.GetComponent<RectTransform>().SetAnchors(relativePosition);
                if (noteLogs.Item1.type == NoteType.Distraction)
                {
                    GameObject missSeparator = Instantiate(graphMissSeparatorPrefab, graphPanel.transform);
                    missSeparator.GetComponent<RectTransform>().anchorMin = new(relativeTime, 0);
                    missSeparator.GetComponent<RectTransform>().anchorMax = new(relativeTime, 1);
                    missSeparator.GetComponent<Image>().color = missColor;
                    graphPoint.GetComponent<Image>().color = missColor;
                    _distraction++;
                    distractionText.text = $"Distraction: {_distraction}";
                }
                else
                {
                    foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in gameController.TimingTimesAndPoints)
                    {
                        if (Mathf.Abs(noteLogs.Item2) <= pair.Value.maxDelay)
                        {
                            graphPoint.GetComponent<Image>().color = pointColors[pair.Key];
                            switch (pair.Key)
                            {
                                case TimingType.Great:
                                    _great++;
                                    greatText.text = $"Great: {_great}";
                                    break;
                                case TimingType.Good:
                                    _good++;
                                    goodText.text = $"Good: {_good}";
                                    GoodTextActive();
                                    break;
                                case TimingType.Ok:
                                    _okay++;
                                    okayText.text = $"Okay: {_okay}";
                                    OkayTextActive();
                                    break;
                            }
                            break;
                        }
                    }
                }
            }
            yield return null;
        }
    }
    public void MissedTextActive()
    {
        Missed.gameObject.SetActive(true);
        Invoke("HideText", 1);
    }
    public void OkayTextActive()
    {
        Okay.gameObject.SetActive(true);
        Invoke("HideOKtext", 1);
    }
    public void GoodTextActive()
    {
        Good.gameObject.SetActive(true);
        Invoke("HideGoodText", 1);
    }
    public void GreatTextActive()
    {
        Great.gameObject.SetActive(true);
        Invoke("HideGreatText", 1);
    }
    public void HideGreatText()
    {
        Great.gameObject.SetActive(false);
    }
    public void HideGoodText()
    {
        Good.gameObject.SetActive(false);
    }
    public void HideOKtext()
    {
        Okay.gameObject.SetActive(false);
    }
    public void HideText()
    {
        Missed.gameObject.SetActive(false);
    }
   
}
