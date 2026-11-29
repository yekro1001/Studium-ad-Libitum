using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryModeUIController : MonoBehaviour
{
    [SerializeField]
    private GameObject songStatsPanel;
    [SerializeField]
    private Transform songListContainer, difficultyListContainer;
    [SerializeField]
    private TMP_Text bestScoreText,bestGradeText, songNameText, mapperText, hintText;
    [SerializeField]
    private Button playButton, backButton, songButtonPrefab, difficultyButtonPrefab;
    [SerializeField]
    private Dictionary<Difficulty, Sprite> difficultyButtonSprites;

    private ImmutableArray<StoryStruct> _story;
    private StoryStruct _selectedChapter;
    private readonly Dictionary<int, string> _numberWords = new()
    {
        { 0, "Zero" },
        { 1, "One" },
        { 2, "Two" },
        { 3, "Three" },
        { 4, "Four" },
        { 5, "Five" },
        { 6, "Six" },
        { 7, "Seven" },
        { 8, "Eight" },
        { 9, "Nine" },
    };

    private void Start()
    {
        _story = StoryManager.instance.SongOrder;

        // add listeners to statis buttons
        playButton.onClick.AddListener(() =>
        {
            if (_selectedChapter.hasCutScene)
            {
                SceneManager.LoadScene("Cutscene");
            }
            else
            {
                SceneManager.LoadScene("Game");
            }
        });
        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        for (int i = 0; i < _story.Length; i++)
        {
            int index = i;
            SongScriptable song = _story[index].song;
            SongScriptable previousSong = null;
            if (index > 0)
            {
                previousSong = _story[index - 1].song;
            }

            // create a chapter button
            Button button = Instantiate(songButtonPrefab, songListContainer);
            button.GetComponentInChildren<TMP_Text>().text = _story[index].isBonusDay ? "Bonus Day" : $"Day {NumberToWord(index)}";
            if (index == 0)
            {
                button.GetComponentInChildren<TMP_Text>().text = _story[index].isBonusDay ? "Bonus Day" : "Prologue";
            }
            // disable if last story is incomplete
            if (previousSong == null || (_story[index].isBonusDay && SaveManager.Save.hasGottenHappyEnding) || (previousSong.maps.Any(m => SaveManager.Save.highScoreInfo.ContainsKey(new() { songName = previousSong.name, mapDifficulty = m.Key }) && SaveManager.Save.highScoreInfo[new() { songName = previousSong.name, mapDifficulty = m.Key }].highscore > 0)))
            {
                button.onClick.AddListener(() => OpenChapterInfo(index));
            }
            else
            {
                button.interactable = false;
            }
        }
        songStatsPanel.SetActive(false);
        playButton.interactable = false;

        if (SaveManager.Save.hasGottenHappyEnding)
        {
            hintText.text = "Hint: You may want to increase the note speed for the bonus song (check out Settings menu)";
        }
    }

    private void OpenChapterInfo(int index)
    {
        songStatsPanel.SetActive(true);
        playButton.interactable = true;
        _selectedChapter = _story[index];
        songNameText.text = $"Song: {_selectedChapter.song.songArtist} - {_selectedChapter.song.songName}";
        Difficulty minDiff = _selectedChapter.song.maps.Keys.Min();

        // clear existing buttons of any
        for (int i = difficultyListContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(difficultyListContainer.GetChild(i).gameObject);
        }

        // create buttons for every available map difficulty
        foreach (Difficulty diff in _selectedChapter.song.maps.Keys.OrderBy(k => k))
        {
            Button button = Instantiate(difficultyButtonPrefab, difficultyListContainer);
            button.GetComponent<Image>().sprite = difficultyButtonSprites[diff];
            button.onClick.AddListener(() => OpenDifficultyInfo(diff, button));
            if (diff == minDiff)
            {
                OpenDifficultyInfo(diff, button);
            }
        }

        // update prefs
        StoryManager.instance.cutsceneIndex = _selectedChapter.whichCutscene;
        PlayerPrefs.SetString("selectedSong", _selectedChapter.song.name);
    }

    private void OpenDifficultyInfo(Difficulty diff, Button button)
    {
        // enable all other buttons and disable pressed one
        foreach (Button otherBtn in difficultyListContainer.GetComponentsInChildren<Button>())
        {
            otherBtn.interactable = otherBtn != button;
        }

        // update UI
        bestScoreText.text = SaveManager.Save.highScoreInfo.ContainsKey(new() { songName = _selectedChapter.song.name, mapDifficulty = diff }) ? SaveManager.Save.highScoreInfo[new() { songName = _selectedChapter.song.name, mapDifficulty = diff }].highscore.ToString() : "0";
        bestGradeText.text = SaveManager.Save.highScoreInfo.ContainsKey(new() { songName = _selectedChapter.song.name, mapDifficulty = diff }) ? SaveManager.Save.highScoreInfo[new() { songName = _selectedChapter.song.name, mapDifficulty = diff }].grade.ToString() : Grades.Nothing.ToString();

        mapperText.text = $"Mapped by {_selectedChapter.song.maps[diff].mapper}";
        
        // update prefs
        PlayerPrefs.SetInt("selectedDifficulty", (int)diff);
    }

    private string NumberToWord(int number)
    {
        return _numberWords[number % 10]; // todo handle numbers above 9
    }
}
