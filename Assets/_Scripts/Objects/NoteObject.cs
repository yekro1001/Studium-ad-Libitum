using System.Collections.Immutable;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public class NoteObject : MonoBehaviour
{
    [HideInInspector]
    public Note note;
    [HideInInspector]
    public NoteTracksController noteTracksController;
    [HideInInspector]
    public DistractionsController distractionController;
    [HideInInspector]
    public float holdTime;

    private RectTransform _holdPanelTransform;
    private int _distractionInfoIndex;

    private void Start()
    {
        transform.localPosition = (SettingsManager.Settings.noteSpeed * note.time + SettingsManager.Settings.noteFramePosition) * Vector3.up;
        switch (note.type)
        {
            case NoteType.Long:
                if (holdTime == 0)
                {
                    note.type = NoteType.Normal;
                    goto default;
                }
                GetComponent<Image>().sprite = noteTracksController.NoteSprites[NoteType.Normal];
                Image holdPanel = Instantiate(noteTracksController.HoldPanelPrefab, transform);
                holdPanel.sprite = noteTracksController.NoteSprites[NoteType.Long];
                holdPanel.color = noteTracksController.NoteColors[NoteType.Long];
                _holdPanelTransform = holdPanel.GetComponent<RectTransform>();
                break;
            case NoteType.Distraction:
                BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
                collider.isTrigger = true;
                collider.size = new(262.5f, 262.5f); // todo parametrize
                ImmutableArray<DistractionInfo> distractionsArray = distractionController.Distractions;
                _distractionInfoIndex = Random.Range(0, distractionsArray.Length);
                GetComponent<Image>().sprite = distractionsArray[_distractionInfoIndex].noteSprite;
                GetComponent<Image>().color = noteTracksController.NoteColors[note.type];
                break;
            default:
                GetComponent<Image>().sprite = noteTracksController.NoteSprites[note.type];
                GetComponent<Image>().color = noteTracksController.NoteColors[note.type];
                break;
        }
    }

    private void Update()
    {
        transform.localPosition = (SettingsManager.Settings.noteSpeed * (note.time - MusicManager.Instance.currentTimeInSeconds) + SettingsManager.Settings.noteFramePosition) * Vector3.up;
        if (_holdPanelTransform && GetComponent<Image>().color.a > 0)
        {
            _holdPanelTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, holdTime * SettingsManager.Settings.noteSpeed);
        }
    }

    public void PlayDistraction()
    {
        distractionController.PlayCutscene(_distractionInfoIndex, false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        distractionController.PlayCutscene(_distractionInfoIndex, true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        distractionController.StopLoopingCutscene(_distractionInfoIndex);
    }
}
