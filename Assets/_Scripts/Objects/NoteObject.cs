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
        transform.localPosition = (SaveManager.Settings.noteSpeed * note.time + SaveManager.Settings.noteFramePosition) * Vector3.up;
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
                Image concreteDistractionImage = new GameObject("Distraction Image", new System.Type[] { typeof(Image) }).GetComponent<Image>();
                concreteDistractionImage.transform.SetParent(transform, false);
                concreteDistractionImage.GetComponent<RectTransform>().anchorMin = 0.2f * Vector2.one;
                concreteDistractionImage.GetComponent<RectTransform>().anchorMax = 0.8f * Vector2.one;
                concreteDistractionImage.GetComponent<RectTransform>().offsetMin = Vector2.zero;
                concreteDistractionImage.GetComponent<RectTransform>().offsetMax = Vector2.zero;
                concreteDistractionImage.sprite = distractionsArray[_distractionInfoIndex].noteSprite;
                concreteDistractionImage.preserveAspect = true;
                goto default;
            default:
                GetComponent<Image>().sprite = noteTracksController.NoteSprites[note.type];
                GetComponent<Image>().color = noteTracksController.NoteColors[note.type];
                break;
        }
    }

    private void Update()
    {
        transform.localPosition = (SaveManager.Settings.noteSpeed * (note.time - MusicManager.Instance.currentTimeInSeconds) + SaveManager.Settings.noteFramePosition) * Vector3.up;
        if (_holdPanelTransform && GetComponent<Image>().color.a > 0)
        {
            _holdPanelTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, holdTime * SaveManager.Settings.noteSpeed);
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
