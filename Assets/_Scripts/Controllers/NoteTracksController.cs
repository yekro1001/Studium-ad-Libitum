using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

public class NoteTracksController : MonoBehaviour
{
    [SerializeField]
    private GameController _gameManager;
    [SerializeField]
    private Button[] tracks;
    [SerializeField]
    private Transform[] noteFrames;
    [SerializeField]
    private NoteObject notePrefab;
    [SerializeField]
    private Image holdPanelPrefab;
    [SerializeField]
    private Dictionary<NoteType, Sprite> noteSprites;

    private Note[][] _mapByTracks;
    private readonly int[] _nextNoteToCheck = new int[4];

    public float SongTime { get; private set; } // todo remove and get from FMOD!!!!
    public Image HoldPanelPrefab => holdPanelPrefab;
    public ImmutableDictionary<NoteType, Sprite> NoteSprites => noteSprites.ToImmutableDictionary();

    private void Start()
    {
        // adjust note frames height
        foreach (Transform noteFrame in noteFrames)
        {
            noteFrame.localPosition = SettingsManager.Settings.noteFramePosition * Vector3.up;
        }

        // assign listeners to buttons
        for (int i = 0; i < tracks.Length; i++)
        {
            int trackIndex = i;

            // add pointer down listener
            Entry pointerDownEntry = new() { eventID = EventTriggerType.PointerDown };
            pointerDownEntry.callback.AddListener(data => OnTrackClicked(trackIndex));
            tracks[trackIndex].GetComponent<EventTrigger>().triggers.Add(pointerDownEntry);

            // add pointer up listener
            Entry pointerUpEntry = new() { eventID = EventTriggerType.PointerUp };
            pointerUpEntry.callback.AddListener(data => { }); // todo track releasing line for long notes
            tracks[trackIndex].GetComponent<EventTrigger>().triggers.Add(pointerUpEntry);
        }

        // arrange notes by track and sort by time
        _mapByTracks = new Note[tracks.Length][];
        foreach (IGrouping<int, Note> group in _gameManager.Song.notes.GroupBy(note => note.track).OrderBy(group => group.Key))
        {
            _mapByTracks[group.Key - 1] = group.OrderBy(note => note.time).ToArray();
        }

        for (int i = 0; i < _mapByTracks.Length; i++)
        {
            // convert null tracks into empty arrays
            if (_mapByTracks[i] == null)
            {
                _mapByTracks[i] = new Note[0];
                continue;
            }

            // spawn notes
            for (int j = 0; j < _mapByTracks[i].Length; j++)
            {
                NoteObject noteObject = Instantiate(notePrefab, tracks[i].transform);
                noteObject.note = _mapByTracks[i][j];
                noteObject.controller = this;
                if (_mapByTracks[i][j].type == NoteType.Long)
                {
                    noteObject.holdTime = _mapByTracks[i][j + 1].time - _mapByTracks[i][j].time;
                }
            }
        }
    }

    private void Update()
    {
        SongTime += Time.deltaTime; // todo remove and get from FMOD!!!!

        // check for missed notes (obviously)
        for (int i = 0; i < _mapByTracks.Length; i++)
        {
            CheckForMissedNotes(i);
        }
    }

    private void CheckForMissedNotes(int trackIndex)
    {
        if (_nextNoteToCheck[trackIndex] >= _mapByTracks[trackIndex].Length)
        {
            return;
        }
        if (SongTime - _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]].time > _gameManager.MaxDelay)
        {
            _gameManager.RegisterNote(new(), float.PositiveInfinity);
            _nextNoteToCheck[trackIndex]++;
            CheckForMissedNotes(trackIndex);
        }
    }

    private void OnTrackClicked(int trackIndex)
    {
        // todo register holds
        if (_nextNoteToCheck[trackIndex] >= _mapByTracks[trackIndex].Length)
        {
            _gameManager.RegisterNote(new(), float.PositiveInfinity);
            return;
        }
        Note nextNote = _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]];
        _gameManager.RegisterNote(nextNote, nextNote.time - SongTime); // todo get from FMOD!!!!
    }

    public void SkipNote(int trackIndex)
    {
        _nextNoteToCheck[trackIndex]++;
    }
}
