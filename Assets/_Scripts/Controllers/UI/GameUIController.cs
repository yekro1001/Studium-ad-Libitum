using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Xasu.HighLevel;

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
    private Dictionary<TimingType, ParticleSystem[]> timingParticleSystems;
    [SerializeField]
    private ParticleSystem[] missParticleSystems;
    [SerializeField]
    private Button endGameButton;
    [Header("End Game UI")]
    [SerializeField]
    private Image gradeImage;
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
    private Dictionary<Grades, Sprite> gradeSprites;

    [Header("Shader")]
    [SerializeField]
    private Material screenBorderMaterial;

    [Header("Audio")]
    private float maxVolume = 1f;
    public float minVolume = 0.2f;

    private void Start()
    {
        endGamePanel.SetActive(false);

        // add button listeners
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
        leaveButton.onClick.AddListener(() =>
        {
            StoryManager.instance.playEndDayCutscene = true;
            SceneManager.LoadScene("Cutscene");
        });
        retryButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetString("selectedSong", gameController.Song.name);
            PlayerPrefs.SetInt("selectedDifficulty", (int)gameController.Difficulty);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });

        // adjust particle colors
        foreach (KeyValuePair<TimingType, ParticleSystem[]> pair in timingParticleSystems)
        {
            foreach (ParticleSystem system in pair.Value)
            {
                ParticleSystem.MainModule main = system.main;
                main.startColor = pointColors[pair.Key];
            }
        }
        foreach (ParticleSystem system in missParticleSystems)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = missColor;
        }

        // adjust end game note counter colors
        greatText.color = pointColors[TimingType.Great];
        goodText.color = pointColors[TimingType.Good];
        okayText.color = pointColors[TimingType.Ok];
        missText.color = missColor;
        distractionText.color = missColor;

        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {gameController.Score}";
        //comboText.text = $"C: {gameController.Combo}";
        //maxComboText.text = $"MC: {gameController.MaxCombo}";
        focusBar.value = gameController.FocusLevel;
        scoreScaleText.text = $"x{gameController.ScoreScale:0.##}";

        MusicManager.Instance.SetVolume(Mathf.Lerp(minVolume, maxVolume, focusBar.value));
        screenBorderMaterial.SetFloat("_BorderStrength", 14 * focusBar.value);
    }

    public void InitiateEndGameSequence()
    {
        //float maxTime = MusicManager.Instance.currentTimeInSeconds; // todo change to total time of the song (mb)
        MusicManager.Instance.StopTrack();

        finalScoreText.text = $"Final Score: {gameController.Score}";
        Grades grade = CalculateGrade(gameController.Score);
        gradeImage.sprite = gradeSprites[grade];
        greatText.text = $"Great: {gameController.TimingCounts[TimingType.Great]}";
        goodText.text = $"Good: {gameController.TimingCounts[TimingType.Good]}";
        okayText.text = $"Okay: {gameController.TimingCounts[TimingType.Ok]}";
        missText.text = $"Miss: {gameController.MissCount}";
        distractionText.text = $"Distraction: {gameController.DistractionCount}";
        endGamePanel.SetActive(true);

        MapIdentifier mapKey = new() { songName = PlayerPrefs.GetString("selectedSong"), mapDifficulty = (Difficulty)PlayerPrefs.GetInt("selectedDifficulty") };
        if (SaveManager.Save.highScoreInfo.ContainsKey(mapKey))
        {
            int highScore = Mathf.Max(gameController.Score, SaveManager.Save.highScoreInfo[mapKey].highscore);
            GradeInfo gradeInfo = new(highScore, CalculateGrade(highScore));
            SaveManager.Save.highScoreInfo[mapKey] = gradeInfo;
        }
        else
        {
            GradeInfo gradeInfo = new(gameController.Score, grade);
            SaveManager.Save.highScoreInfo[mapKey] = gradeInfo;
        }

        PlayerPrefs.DeleteKey("selectedSong");
        PlayerPrefs.DeleteKey("selectedDifficulty");
    }

    private Grades CalculateGrade(int Score)
    {
        Grades grade;
        grade = Grades.F;
        if (gameController.Song.winningScore < Score)
        {
            int ammountOfGradeAbovePass = 2;
            grade = Grades.C;
            int scoreDiffrence = Score - gameController.Song.winningScore;
            int scoreSection = (gameController.Song.maxGradeScore - gameController.Song.winningScore) / ammountOfGradeAbovePass;
            
            if(scoreSection<= 0)
            {
                scoreSection = 1;
            }

            int gradeIncreased = scoreDiffrence / scoreSection;

            if (gradeIncreased > ammountOfGradeAbovePass)
            {
                gradeIncreased = ammountOfGradeAbovePass;
            }
            grade += gradeIncreased;
        }

        return grade;
    }
    //private IEnumerator DrawGraph(float maxTime, float maxDelay)
    //{
    //    foreach (Tuple<Note, float> noteLogs in gameController.PressLogs)
    //    {
    //        if (Mathf.Abs(noteLogs.Item2) > maxDelay)
    //        {
    //            GameObject missSeparator = Instantiate(graphMissSeparatorPrefab, graphPanel.transform);
    //            float relativeTime = Mathf.InverseLerp(0, maxTime, noteLogs.Item1.time);
    //            missSeparator.GetComponent<RectTransform>().anchorMin = new(relativeTime, 0);
    //            missSeparator.GetComponent<RectTransform>().anchorMax = new(relativeTime, 1);
    //            missSeparator.GetComponent<Image>().color = missColor;
    //            _miss++;
    //            missText.text = $"Miss: {_miss}";
    //        }
    //        else
    //        {
    //            GameObject graphPoint = Instantiate(graphPointPrefab, graphPanel.transform);
    //            float relativeTime = Mathf.InverseLerp(0, maxTime, noteLogs.Item1.time);
    //            float relativeDelay = Mathf.InverseLerp(-maxDelay, maxDelay, noteLogs.Item2);
    //            Vector2 relativePosition = new(relativeTime, relativeDelay);
    //            graphPoint.GetComponent<RectTransform>().SetAnchors(relativePosition);
    //            if (noteLogs.Item1.type == NoteType.Distraction)
    //            {
    //                GameObject missSeparator = Instantiate(graphMissSeparatorPrefab, graphPanel.transform);
    //                missSeparator.GetComponent<RectTransform>().anchorMin = new(relativeTime, 0);
    //                missSeparator.GetComponent<RectTransform>().anchorMax = new(relativeTime, 1);
    //                missSeparator.GetComponent<Image>().color = missColor;
    //                graphPoint.GetComponent<Image>().color = missColor;
    //                _distraction++;
    //                distractionText.text = $"Distraction: {_distraction}";
    //            }
    //            else
    //            {
    //                foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in gameController.TimingTimesAndPoints)
    //                {
    //                    if (Mathf.Abs(noteLogs.Item2) <= pair.Value.maxDelay)
    //                    {
    //                        graphPoint.GetComponent<Image>().color = pointColors[pair.Key];
    //                        switch (pair.Key)
    //                        {
    //                            case TimingType.Great:
    //                                _great++;
    //                                greatText.text = $"Great: {_great}";
    //                                break;
    //                            case TimingType.Good:
    //                                _good++;
    //                                goodText.text = $"Good: {_good}";
    //                                break;
    //                            case TimingType.Ok:
    //                                _okay++;
    //                                okayText.text = $"Okay: {_okay}";
    //                                break;
    //                        }
    //                        break;
    //                    }
    //                }
    //            }
    //        }
    //        yield return null;
    //    }
    //}

    public void EmitHitResponse(int trackIndex, TimingType timing)
    {
        ParticleSystem targetSystem = timingParticleSystems[timing][trackIndex];
        targetSystem.Emit(1);
    }

    public void EmitMissResponse(int trackIndex)
    {
        ParticleSystem targetSystem = missParticleSystems[trackIndex];
        targetSystem.Emit(1);
    }
}
