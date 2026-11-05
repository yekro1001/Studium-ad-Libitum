using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour // todo make into controller?
{
    [SerializeField]
    private GameUIController _gameUIController;
    [SerializeField]
    private NoteTracksController _noteTracksController;
    [SerializeField]
    private SongScriptable song;
    [SerializeField]
    private Dictionary<TimingType, TimingTypeInfo> timingTimesAndPoints;
    [SerializeField]
    [Min(0)]
    private int missScorePenalty;
    [SerializeField]
    [Min(0)]
    private float missFocusLevelDrain;

    private int _score;
    private float _focusLevel;

    public SongScriptable Song => song;
    public float MaxDelay => timingTimesAndPoints[TimingType.Ok].maxDelay;
    public int Score => _score;
    public float FocusLevel => _focusLevel;

    private static GameManager _instance;
    public static GameManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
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
