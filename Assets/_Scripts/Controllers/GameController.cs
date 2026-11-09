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

    private SongScriptable _song;
    private int _score;
    private int _combo;
    private int _maxCombo;
    private float _focusLevel;
    private List<Vector2> _pressLogs = new();

    public SongScriptable Song => _song;
    public ImmutableDictionary<TimingType, TimingTypeInfo> TimingTimesAndPoints => timingTimesAndPoints.ToImmutableDictionary();
    public float MaxDelay => timingTimesAndPoints.Values.Max(t => t.maxDelay);
    public int Score => _score;
    public int Combo => _combo;
    public int MaxCombo => _maxCombo;
    public float FocusLevel => _focusLevel;
    public ImmutableList<Vector2> PressLogs => _pressLogs.ToImmutableList();
    [SerializeField]
    GameUIController gameUIController;
    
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

    public bool RegisterNote(Note note, float time)
    {
        float delay = MusicManager.Instance.currentTimeInSeconds - time;
        _pressLogs.Add(new(MusicManager.Instance.currentTimeInSeconds, note.type == NoteType.Distraction ? float.NegativeInfinity : delay));

        float absDelay = Mathf.Abs(delay);
        bool isValid = false;
        foreach (KeyValuePair<TimingType, TimingTypeInfo> pair in timingTimesAndPoints)
        {
            if (absDelay <= pair.Value.maxDelay)
            {
                isValid = true;
                if (note.type != NoteType.Distraction)
                {
                    _score += pair.Value.points + Mathf.RoundToInt(pair.Value.points * (maxFocusScoreScale - 1) * FocusLevel);
                    _focusLevel += pair.Value.focusLevelGrowth;
                    _combo++;
                    _maxCombo = Mathf.Max(_maxCombo, _combo);
                    Debug.Log(pair.Key); // todo ui
                }
                else
                {
                    _score -= distractionScorePenalty;
                    _focusLevel -= distractionFocusDrain;
                    _combo = 0;
                    Debug.Log("Distraction"); // todo ui
                }
                break;
            }
        }
        if (!isValid && note.type != NoteType.Distraction)
        {
            // register miss
            _focusLevel -= missFocusLevelDrain;
            _score -= missScorePenalty;
            _combo = 0;
            Debug.Log("Miss"); // todo ui
            gameUIController.MissedTextActive();
            
        }

        // clamp focus
        _focusLevel = Mathf.Clamp01(_focusLevel);

        // update UI
        _gameUIController.UpdateUI();

        return isValid;
    }
}
