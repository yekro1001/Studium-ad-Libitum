using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class NoteObject : MonoBehaviour
{
    [HideInInspector]
    public Note note;
    [HideInInspector]
    public NoteTracksController controller;

    private void Start()
    {
        transform.localPosition = (SettingsManager.Settings.noteSpeed * note.time + SettingsManager.Settings.noteFramePosition) * Vector3.up;
        GetComponent<Image>().sprite = controller.NoteSprites[note.type];
    }

    private void Update()
    {
        // todo get SongTime from FMOD!!!!
        transform.localPosition = (SettingsManager.Settings.noteSpeed * (note.time - controller.SongTime) + SettingsManager.Settings.noteFramePosition) * Vector3.up;
    }
}
