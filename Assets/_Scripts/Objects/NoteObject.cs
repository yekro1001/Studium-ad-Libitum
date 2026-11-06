using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class NoteObject : MonoBehaviour
{
    [HideInInspector]
    public Note note;
    [HideInInspector]
    public NoteTracksController controller;
    [HideInInspector]
    public float holdTime;

    private RectTransform _holdPanelTransform;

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
                GetComponent<Image>().sprite = controller.NoteSprites[NoteType.Normal];
                Image holdPanel = Instantiate(controller.HoldPanelPrefab, transform);
                holdPanel.sprite = controller.NoteSprites[NoteType.Long];
                _holdPanelTransform = holdPanel.GetComponent<RectTransform>();
                break;
            default:
                GetComponent<Image>().sprite = controller.NoteSprites[note.type];
                break;
        }
    }

    private void Update()
    {
        // todo get SongTime from FMOD!!!!
        transform.localPosition = (SettingsManager.Settings.noteSpeed * (note.time - controller.SongTime) + SettingsManager.Settings.noteFramePosition) * Vector3.up;
        if (_holdPanelTransform && GetComponent<Image>().color.a > 0)
        {
            _holdPanelTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, holdTime * SettingsManager.Settings.noteSpeed);
        }
    }
}
