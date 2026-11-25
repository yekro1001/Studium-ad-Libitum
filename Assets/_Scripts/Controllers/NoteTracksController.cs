using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

public class NoteTracksController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private DistractionsController distractionsController;
    [SerializeField]
    private EventTrigger[] tracks;
    [SerializeField]
    private Transform[] noteFrames;
    [Header("Prefabs")]
    [SerializeField]
    private NoteObject notePrefab;
    [SerializeField]
    private Image holdPanelPrefab;
    [Header("Values")]
    [SerializeField]
    private Dictionary<NoteType, Sprite> noteSprites;
    [SerializeField]
    private Dictionary<NoteType, Color> noteColors;
    [SerializeField]
    private Color trackHighlightedColor;
    [SerializeField]
    private Sprite noteFramePressedSprite;

    private Color _trackNormalColor;
    private Sprite _noteFrameReleasedSprite;
    private Note[][] _mapByTracks;
    private int[] _nextNoteToCheck;
    private RectTransform[] _currentHoldPanel;

    public Image HoldPanelPrefab => holdPanelPrefab;
    public ImmutableDictionary<NoteType, Sprite> NoteSprites => noteSprites.ToImmutableDictionary();
    public ImmutableDictionary<NoteType, Color> NoteColors => noteColors.ToImmutableDictionary();

    [Header("Audio")]
    [SerializeField]
    private AudioPressFeedback audioPressFeedback;

    private void Start()
    {
        _trackNormalColor = tracks[0].GetComponent<Image>().color;
        _noteFrameReleasedSprite = noteFrames[0].GetComponent<Image>().sprite;

        // init arrays
        _mapByTracks = new Note[tracks.Length][];
        _nextNoteToCheck = new int[tracks.Length];
        _currentHoldPanel = new RectTransform[tracks.Length];

        // adjust note frames height
        foreach (Transform noteFrame in noteFrames)
        {
            noteFrame.localPosition = SaveManager.Settings.noteFramePosition * Vector3.up;
        }

        // assign listeners to buttons
        for (int i = 0; i < tracks.Length; i++)
        {
            int trackIndex = i;

            // add pointer down listener
            Entry pointerDownEntry = new() { eventID = EventTriggerType.PointerDown };
            pointerDownEntry.callback.AddListener(data => OnTrackPressed(trackIndex));
            tracks[trackIndex].triggers.Add(pointerDownEntry);

            // add pointer up listener
            Entry pointerUpEntry = new() { eventID = EventTriggerType.PointerUp };
            pointerUpEntry.callback.AddListener(data => OnTrackReleased(trackIndex)); // todo track releasing line for long notes
            tracks[trackIndex].triggers.Add(pointerUpEntry);
        }

        // arrange notes by track and sort by time
        foreach (IGrouping<int, Note> group in JsonConvert.DeserializeObject<Note[]>(gameController.Song.maps[gameController.Difficulty].map.text).GroupBy(note => note.track).OrderBy(group => group.Key))
        {
            _mapByTracks[group.Key] = group.OrderBy(note => note.time).ToArray();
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
                noteObject.noteTracksController = this;
                noteObject.distractionController = distractionsController;
                if (_mapByTracks[i][j].type == NoteType.Long)
                {
                    if (j < _mapByTracks[i].Length - 1)
                    {
                        noteObject.holdTime = _mapByTracks[i][j + 1].time - _mapByTracks[i][j].time;
                        _mapByTracks[i][j + 1].type = NoteType.Normal;
                    }
                    else
                    {
                        _mapByTracks[i][j].type = NoteType.Normal;
                    }
                }
            }
        }
    }

    private void Update()
    {
        // check for missed notes (obviously)
        for (int i = 0; i < _mapByTracks.Length; i++)
        {
            CheckForMissedNotes(i);
        }

        // adjust hold panels heights
        for (int i = 0; i < _currentHoldPanel.Length; i++)
        {
            if (_currentHoldPanel[i])
            {
                _currentHoldPanel[i].SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (_mapByTracks[i][_nextNoteToCheck[i]].time - MusicManager.Instance.currentTimeInSeconds) * SaveManager.Settings.noteSpeed);
            }
        }
    }

    private void CheckForMissedNotes(int trackIndex)
    {
        if (_nextNoteToCheck[trackIndex] >= _mapByTracks[trackIndex].Length)
        {
            return;
        }
        if (MusicManager.Instance.currentTimeInSeconds - _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]].time > gameController.MaxDelay)
        {
            gameController.RegisterNote(_mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]], float.PositiveInfinity);
            Note note = _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]];
            NoteObject noteObj = FindObjectsByType<NoteObject>().First(obj => obj.note == note);
            Color newColor = noteObj.GetComponent<Image>().color;
            newColor.a *= 0.25f;
            noteObj.GetComponent<Image>().color = newColor;
            if (_currentHoldPanel[trackIndex])
            {
                _currentHoldPanel[trackIndex].GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0);
                _currentHoldPanel[trackIndex] = null;
            }
            if (note.type == NoteType.Long)
            {
                Image holdPanelImage = noteObj.transform.GetChild(0).GetComponent<Image>();
                newColor = holdPanelImage.GetComponent<Image>().color;
                newColor.a *= 0.25f;
                holdPanelImage.color = newColor;
            }
            _nextNoteToCheck[trackIndex]++;
            CheckForMissedNotes(trackIndex);
        }
    }

    private void OnTrackPressed(int trackIndex)
    {
        tracks[trackIndex].GetComponent<Image>().color = trackHighlightedColor;
        noteFrames[trackIndex].GetComponent<Image>().sprite = noteFramePressedSprite;

        // Audio
        audioPressFeedback.PlayPressSoundEffect();

        // if no notes - register miss
        if (_nextNoteToCheck[trackIndex] >= _mapByTracks[trackIndex].Length)
        {
            gameController.RegisterNote(new(), float.PositiveInfinity);
            return;
        }
        Note nextNote = _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]];

        // if not miss - adjust note track visual part
        if (gameController.RegisterNote(nextNote, nextNote.time))
        {
            NoteObject noteObj = FindObjectsByType<NoteObject>().First(obj => obj.note == nextNote);
            noteObj.GetComponent<Image>().color = new();
            _nextNoteToCheck[trackIndex]++;

            // if hold note - ender hold mode (applies a miss if released too early)
            if (nextNote.type == NoteType.Long)
            {
                _currentHoldPanel[trackIndex] = noteObj.transform.GetChild(0).GetComponent<RectTransform>();
                _currentHoldPanel[trackIndex].SetParent(noteFrames[trackIndex], false);
            }
            // if end of hold note - hide hold panel
            else if (noteObj.transform.childCount > 0)
            {
                noteObj.transform.GetChild(0).GetComponent<Image>().color = new();
            }

            // if distraction note - play cutscene
            if (noteObj.note.type == NoteType.Distraction)
            {
                noteObj.PlayDistraction();
            }
        }


    }

    private void OnTrackReleased(int trackIndex)
    {
        tracks[trackIndex].GetComponent<Image>().color = _trackNormalColor;
        noteFrames[trackIndex].GetComponent<Image>().sprite = _noteFrameReleasedSprite;

        if (!_currentHoldPanel[trackIndex])
        {
            return;
        }
        RectTransform holdPanel = _currentHoldPanel[trackIndex];
        _currentHoldPanel[trackIndex] = null;

        //audio
        audioPressFeedback.PlayPressSoundEffect();

        if (_nextNoteToCheck[trackIndex] >= _mapByTracks[trackIndex].Length)
        {
            gameController.RegisterNote(new(), float.PositiveInfinity);
            return;
        }
        Note nextNote = _mapByTracks[trackIndex][_nextNoteToCheck[trackIndex]];

        NoteObject noteObj = FindObjectsByType<NoteObject>().First(obj => obj.note == nextNote);
        if (gameController.RegisterNote(nextNote, nextNote.time))
        {
            noteObj.GetComponent<Image>().color = new();
            holdPanel.GetComponent<Image>().color = new();
            _nextNoteToCheck[trackIndex]++;
        }
        else
        {
            Color newColor = holdPanel.GetComponent<Image>().color;
            newColor.a *= 0.25f;
            holdPanel.GetComponent<Image>().color = newColor;
            holdPanel.transform.SetParent(noteObj.transform, true);
        }
    }
}
