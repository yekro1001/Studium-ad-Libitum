using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameUIController _gameUIController;
    [SerializeField]
    private NoteTracksController _noteTracksController;
    [Header("Values")]
    [SerializeField]
    private Dictionary<TimingType, TimingTypeInfo> timingTimesAndPoints;
    [SerializeField]
    [Min(0)]
    private int missScorePenalty, distractionScorePenalty;
    [SerializeField]
    [Min(0)]
    private float missFocusLevelDrain, distractionFocusDrain, defaultFocusLevel;
    [SerializeField]
    [Min(1)]
    private float maxFocusScoreScale;
    public GameUIController gameUIController;

    private SongScriptable _song;
    private int _score;
    private int _combo;
    private int _maxCombo;
    private float _focusLevel;
    private readonly List<Tuple<Note, float>> _pressLogs = new();

    public SongScriptable Song => _song;
    public ImmutableDictionary<TimingType, TimingTypeInfo> TimingTimesAndPoints => timingTimesAndPoints.ToImmutableDictionary();
    public float MaxDelay => timingTimesAndPoints.Values.Max(t => t.maxDelay);
    public int Score => _score;
    public int Combo => _combo;
    public int MaxCombo => _maxCombo;
    public float FocusLevel => _focusLevel;
    public float ScoreScale => _focusLevel * maxFocusScoreScale;
    public ImmutableList<Tuple<Note, float>> PressLogs => _pressLogs.ToImmutableList();
    
    private void Awake()
    {
        // set default focus
        _focusLevel = defaultFocusLevel;

        // load song and map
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
        // start playing the song
        MusicManager.Instance.PlayTrack(_song.songEvent);

        // sort dictionary in case timings are not in order
        timingTimesAndPoints = timingTimesAndPoints.OrderBy(pair => pair.Value.maxDelay).ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    private void Update()
    {
        // end level when song has played
        if (MusicManager.Instance.HasTrackEnded())
        {
            MusicManager.Instance.StopTrack();
            _gameUIController.InitiateEndGameSequence();
            Debug.Log("Game end");
        }
    }

    public bool RegisterNote(Note note, float time)
    {
        float delay = MusicManager.Instance.currentTimeInSeconds - time;
        if (note.type != NoteType.Distraction || time != float.PositiveInfinity)
        {
            _pressLogs.Add(new(note, -delay));
        }

        float absDelay = Mathf.Abs(delay);
        bool isValid = false;
        foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in timingTimesAndPoints)
        {
            if (absDelay <= pair.Value.maxDelay)
            {
                isValid = true;
                if (note.type != NoteType.Distraction)
                {
                    _score += Mathf.RoundToInt(pair.Value.points * maxFocusScoreScale * FocusLevel);
                    _focusLevel += pair.Value.focusLevelGrowth;
                    _combo++;
                    _maxCombo = Mathf.Max(_maxCombo, _combo);
                    Debug.Log(pair.Key); // todo ui
                    switch (pair.Key)
                  {
                        case TimingType.Ok:
                        Debug.Log("OK");
                            gameUIController.OkayTextActive();
                            break;
                        case TimingType.Good:
                        Debug.Log("good");
                            gameUIController.GoodTextActive();
                            break;
                        case TimingType.Great:
                            gameUIController.GreatTextActive();
                         Debug.Log("great");
                            break;
                    }

                }
                else
                {
                    _score -= distractionScorePenalty;
                    _focusLevel -= distractionFocusDrain;
                    _combo = 0;
                    _gameUIController.PlayDistractionCutscene();
                    Debug.Log("Distraction"); // todo ui

                }
                break;
            }
        }
        if (!isValid && (note.type != NoteType.Distraction || time != float.PositiveInfinity))
        {
            // register miss
            _focusLevel -= missFocusLevelDrain;
            _score -= missScorePenalty;
            _combo = 0;
            Debug.Log("Miss"); // todo ui
            _gameUIController.MissedTextActive();
            
        }

        // clamp focus
        _focusLevel = Mathf.Clamp01(_focusLevel);

        // update UI
        _gameUIController.UpdateUI();

        return isValid;
    }
}
