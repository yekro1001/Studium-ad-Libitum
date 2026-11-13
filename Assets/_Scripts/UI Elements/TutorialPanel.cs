using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPanel : MonoBehaviour
{
    [SerializeField]
    private TMP_Text titleText, contentText, pageText;
    [SerializeField]
    private Button previousButton, nextButton;

    [SerializeField]
    private Image image;
    [HideInInspector]
    public Action onClose;

    private TutorialData _currentTutorial;
    private int _currentIndex;

    private void Start()
    {
        previousButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);
        ReloadTutorialPanel();
    }

    public void ShowPopup(TutorialData data)
    {
        _currentTutorial = data;
        titleText.text = data.name;
        contentText.text = data.content;
        gameObject.SetActive(true);
        SetPage(0);

        // hide unused elements
        contentText.gameObject.SetActive(!string.IsNullOrEmpty(data.content));
        image.gameObject.SetActive(data.sprites.Length > 0);
        ReloadTutorialPanel();
    }

    public void HidePopup()
    {
        gameObject.SetActive(false);
    }

    private void PreviousPage()
    {
        SetPage(_currentIndex - 1);
    }

    private void NextPage()
    {
        SetPage(_currentIndex + 1);
    }

    private void SetPage(int index)
    {
        _currentIndex = index;

        // close panel if out of images
        if (index >= _currentTutorial.sprites.Length && index > 0)
        {
            HidePopup();
            onClose();
            return;
        }

        // special case: no images
        if (_currentTutorial.sprites.Length == 0)
        {
            pageText.text = string.Empty;
            nextButton.GetComponentInChildren<TMP_Text>().text = "Got it";

            image.gameObject.SetActive(false);
            previousButton.gameObject.SetActive(false);
            ReloadTutorialPanel();
            return;
        }

        // special case: one image
        if (_currentTutorial.sprites.Length == 1)
        {
            image.sprite = _currentTutorial.sprites[0];
            pageText.text = string.Empty;
            nextButton.GetComponentInChildren<TMP_Text>().text = "Got it";

            image.gameObject.SetActive(true);
            previousButton.gameObject.SetActive(false);
            ReloadTutorialPanel();
            return;
        }

        // set image according to page
        image.sprite = _currentTutorial.sprites[index];
        pageText.text = $"{index + 1}/{_currentTutorial.sprites.Length}";
        previousButton.interactable = index != 0;
        nextButton.GetComponentInChildren<TMP_Text>().text = (index >= _currentTutorial.sprites.Length - 1) ? "Got it" : ">";

        image.gameObject.SetActive(true);
        previousButton.gameObject.SetActive(true);
        ReloadTutorialPanel();
    }

    private void ReloadTutorialPanel() // to prevent spacing lag
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform.GetChild(0).GetComponent<RectTransform>());
    }
}
