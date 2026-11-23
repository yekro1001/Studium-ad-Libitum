using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnityEngine;
using Xasu.HighLevel;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameUIController gameUIController;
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

    private SongScriptable _song;
    private Difficulty _difficulty;
    private int _score;
    private int _combo;
    private int _maxCombo;
    private float _focusLevel;
    private float _unscaledAccuracyPoints;
    private readonly List<Tuple<Note, float>> _pressLogs = new();
    private bool _isGameOver;

    public SongScriptable Song => _song;
    public Difficulty Difficulty => _difficulty;
    public ImmutableDictionary<TimingType, TimingTypeInfo> TimingTimesAndPoints => timingTimesAndPoints.ToImmutableDictionary();
    public float MaxDelay => timingTimesAndPoints.Values.Max(t => t.maxDelay);
    public int Score => _score;
    public int Combo => _combo;
    public int MaxCombo => _maxCombo;
    public float FocusLevel => _focusLevel;
    public float ScoreScale => _focusLevel * maxFocusScoreScale;
    public float Accuracy => (_pressLogs.Count == 0) ? 0 : _unscaledAccuracyPoints / _pressLogs.Count;
    public float missMuteDuration;
    [Tooltip("how much to dampen the volume on miss, volume is between 0 and 1")]
    [Range(0, 1)] public float missVolume = 0.5f;
    public ImmutableList<Tuple<Note, float>> PressLogs => _pressLogs.ToImmutableList();


    [Header("Fmod Events")]
    public EventReference distractionNoteHit;
    private EventInstance _distractionNoteHitInstance;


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
            SongScriptable[] allSongs = Resources.LoadAll<SongScriptable>("SoundEffects");
            _song = allSongs[Random.Range(0, allSongs.Length)];
        }
        finally
        {
            PlayerPrefs.DeleteKey("selectedSong");
        }

        _difficulty = (Difficulty)PlayerPrefs.GetInt("selectedDifficulty", 0);
        if (!_song.maps.ContainsKey(_difficulty))
        {
            Debug.LogWarning("Difficulty not found, choosing easiest available...");
            _difficulty = _song.maps.Keys.First();
            // todo add adding player pref from level select
        }
        PlayerPrefs.DeleteKey("selectedDifficulty");
    }

    private void Start()
    {
        // start playing the song
        MusicManager.Instance.PlayTrack(_song.songEvent);

        // create fmod event instance
        _distractionNoteHitInstance = RuntimeManager.CreateInstance(distractionNoteHit);

        // sort dictionary in case timings are not in order
        timingTimesAndPoints = timingTimesAndPoints.OrderBy(pair => pair.Value.maxDelay).ToDictionary(pair => pair.Key, pair => pair.Value);

        // log song start
        if (SaveManager.Instance.XasuEnabled)
        {
            // todo add game settings to context extension
            CompletableTracker.Instance.Initialized(_song.name.Replace(" ", "_"), CompletableTracker.CompletableType.Level);
        }
    }

    private void Update()
    {
        // end level when song has played
        if (!_isGameOver && MusicManager.Instance.HasTrackEnded())
        {
            _isGameOver = true;
            MusicManager.Instance.ResetMarker();
            gameUIController.InitiateEndGameSequence();

            // log song completion
            if (SaveManager.Instance.XasuEnabled)
            {
                CompletableTracker.Instance.Completed(_song.name.Replace(" ", "_")).WithScoreRaw(_score).WithCompletion(true).WithResultExtensions(new()
                {
                    { $"https://{SaveManager.Instance.IdentifierPlaceholder}/maxCombo", _maxCombo },
                    { $"https://{SaveManager.Instance.IdentifierPlaceholder}/accuracy", Accuracy },
                });
            }
        }
    }

    public bool RegisterNote(Note note, float time)
    {
        float delay = MusicManager.Instance.currentTimeInSeconds - time;
        float absDelay = Mathf.Abs(delay);

        // if track was pressed but no notes appeared before - forgive player
        if (_pressLogs.Count == 0 && time != float.PositiveInfinity && absDelay > MaxDelay)
        {
            return false;
        }

        if (note.type != NoteType.Distraction || time != float.PositiveInfinity)
        {
            _pressLogs.Add(new(note, -delay));
        }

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
                    _unscaledAccuracyPoints += timingTimesAndPoints[pair.Key].percentage;

                    // audio feedback
                    //MusicManager.Instance.SetVolume(1f);

                    switch (pair.Key)
                    {
                        case TimingType.Ok:
                            gameUIController.OkayTextActive();
                            break;
                        case TimingType.Good:
                            gameUIController.GoodTextActive();
                            break;
                        case TimingType.Great:
                            gameUIController.GreatTextActive();
                            break;
                    }

                    // log note
                    if (SaveManager.Instance.XasuEnabled)
                    {
                        GameObjectTracker.Instance.Interacted($"{_song.name.Replace(" ", "_")}_note_{note.track}_{Mathf.RoundToInt(note.time * 1000)}").WithResponse(pair.Key.ToString()).WithContextExtension($"https://{SaveManager.Instance.IdentifierPlaceholder}/currentScore", _score);
                    }
                }
                else
                {
                    _score -= distractionScorePenalty;
                    _focusLevel -= distractionFocusDrain;
                    _combo = 0;
                    //gameUIController.PlayDistractionCutscene();

                    // play distraction sound
                    _distractionNoteHitInstance.start();

                    // log distraction
                    if (SaveManager.Instance.XasuEnabled)
                    {
                        GameObjectTracker.Instance.Interacted($"{_song.name.Replace(" ", "_")}_note_{note.track}_{Mathf.RoundToInt(note.time * 1000)}").WithResponse("Distraction").WithContextExtension($"https://{SaveManager.Instance.IdentifierPlaceholder}/currentScore", _score);
                    }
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
            gameUIController.MissedTextActive();

            // trigger miss sound effect
            //MusicManager.Instance.SetVolume(missVolume);

            // log miss
            if (SaveManager.Instance.XasuEnabled)
            {
                GameObjectTracker.Instance.Interacted($"{_song.name.Replace(" ", "_")}_note_{note.track}_{Mathf.RoundToInt(note.time * 1000)}").WithResponse("Miss").WithContextExtension($"https://{SaveManager.Instance.IdentifierPlaceholder}/currentScore", _score);
            }
        }

        // clamp focus
        _focusLevel = Mathf.Clamp01(_focusLevel);

        // update UI
        gameUIController.UpdateUI();

        return isValid;
    }
}
