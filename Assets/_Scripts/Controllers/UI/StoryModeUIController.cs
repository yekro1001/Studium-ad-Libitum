using System.Collections.Generic;
using System.Collections.Immutable;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryModeUIController : MonoBehaviour
{
    [SerializeField]
    private Transform songListContainer, difficultyListContainer;
    [SerializeField]
    private Button songButtonPrefab, difficultyButtonPrefab;
    [SerializeField]
    private Dictionary<Difficulty, Color> difficultyButtonColors;

    private ImmutableArray<StoryStruct> _story;
    private readonly Dictionary<int, string> _numberWords = new()
    {
        { 0, "zero" },
        { 1, "one" },
        { 2, "two" },
        { 3, "three" },
        { 4, "four" },
        { 5, "five" },
        { 6, "six" },
        { 7, "seven" },
        { 8, "eight" },
        { 9, "nine" },
    };

    private void Start()
    {
        _story = StoryManager.instance.SongOrder;
        for (int i = 0; i < _story.Length; i++)
        {
            int index = i;
            Button button = Instantiate(songButtonPrefab, songListContainer);
            button.GetComponentInChildren<TMP_Text>().text = $"Day {NumberToWord(index + 1)}";
            // todo disable if last story is incomplete
            button.onClick.AddListener(() => OpenChapterInfo(index));
        }
    }

    private void OpenChapterInfo(int index)
    {
        StoryStruct storyChapter = _story[index];
        // todo
    }

    private string NumberToWord(int number)
    {
        return _numberWords[number % 10]; // todo handle numbers above 9
    }
}
