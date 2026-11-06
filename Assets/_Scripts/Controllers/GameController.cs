using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [SerializeField]
    private GameUIController _gameUIController;
    [SerializeField]
    private NoteTracksController _noteTracksController;
    [SerializeField]
    private Dictionary<TimingType, TimingTypeInfo> timingTimesAndPoints;
    [SerializeField]
    [Min(0)]
    private int missScorePenalty;
    [SerializeField]
    [Min(0)]
    private float missFocusLevelDrain;

    private SongScriptable _song;
    private int _score;
    private float _focusLevel;

    public SongScriptable Song => _song;
    public float MaxDelay => timingTimesAndPoints.Values.Max(t => t.maxDelay);
    public int Score => _score;
    public float FocusLevel => _focusLevel;

    private void Awake()
    {
        string selectedSong = PlayerPrefs.GetString("selectedSong", null);
        try
        {
            _song = Resources.Load<SongScriptable>("Songs/" + selectedSong);
            if (!_song)
            {
                throw new NullReferenceException("_song is null");
            }
        }
        catch
        {
            Debug.LogWarning("Song not found, choosing random...");
            SongScriptable[] allSongs = Resources.LoadAll<SongScriptable>("Songs");
            _song = allSongs[Random.Range(0, allSongs.Length)];
        }
        finally
        {
            PlayerPrefs.DeleteKey("selectedSong");
        }
    }

    private void Start()
    {
        // sort dictionary in case timings are not in order
        timingTimesAndPoints = timingTimesAndPoints.OrderBy(pair => pair.Value.maxDelay).ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    public void RegisterNote(Note note, float delay)
    {
        float absDelay = Mathf.Abs(delay);
        bool isValid = false;
        foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in timingTimesAndPoints)
        {
            if (absDelay <= pair.Value.maxDelay)
            {
                _score += pair.Value.points;
                _focusLevel += pair.Value.focusLevelGrowth;
                FindObjectsByType<NoteObject>().First(obj => obj.note == note).GetComponent<Image>().color = new();
                _noteTracksController.SkipNote(note.track - 1);
                isValid = true;
                Debug.Log(pair.Key);
                break;
            }
        }
        if (!isValid)
        {
            // register miss
            _focusLevel -= missFocusLevelDrain;
            _score -= missScorePenalty;
            Debug.Log("Miss");
        }

        // update UI
        _gameUIController.UpdateScore(_score);
        // todo more UI
    }
}
