using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(Image))]

[RequireComponent(typeof(RectTransform))]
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
                holdPanel.color = controller.NoteColors[NoteType.Long];
                _holdPanelTransform = holdPanel.GetComponent<RectTransform>();
                break;
            case NoteType.Distraction:
                BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
                collider.isTrigger = true;
                collider.size = new(262.5f, 262.5f); // todo parametrize
                // todo assign random distraction
                goto default;
            default:
                GetComponent<Image>().sprite = controller.NoteSprites[note.type];
                GetComponent<Image>().color = controller.NoteColors[note.type];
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // todo start looping
        Debug.Log("distraction note entered the chat");
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // todo stop looping
        Debug.Log("distraction note left the chat");
    }
}
