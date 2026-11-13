using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPanel : MonoBehaviour
{
    [SerializeField]
    private TMP_Text titleText, contentText, pageText;

    [SerializeField]
    private Image image;
    [SerializeField]
    private Slider timeSlider;
    [HideInInspector]
    public Action onClose;

    private TutorialData _currentTutorial;
    private int _currentIndex;

    private void Start()
    {
        ReloadTutorialPanel();
    }

    public void ShowPopup(TutorialData data, float timePerPage)
    {
        _currentTutorial = data;

        titleText.text = data.name;
        contentText.text = data.content;
        gameObject.SetActive(true);
        SetPage(0);
        StartCoroutine(PageTimerCoroutine(timePerPage));

        // hide unused elements
        contentText.gameObject.SetActive(!string.IsNullOrEmpty(data.content));
        image.gameObject.SetActive(data.sprites.Length > 0);
        ReloadTutorialPanel();
    }

    public void HidePopup()
    {
        gameObject.SetActive(false);
    }

    public void PreviousPage()
    {
        SetPage(_currentIndex - 1);
    }

    public void NextPage()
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
            StopAllCoroutines();
            onClose();
            return;
        }

        // special case: no images
        if (_currentTutorial.sprites.Length == 0)
        {
            pageText.text = string.Empty;
        }
        // special case: one image
        else if (_currentTutorial.sprites.Length == 1)
        {
            image.sprite = _currentTutorial.sprites[0];
            pageText.text = string.Empty;
        }
        else
        {
            // set image according to page
            image.sprite = _currentTutorial.sprites[index];
            pageText.text = $"{index + 1}/{_currentTutorial.sprites.Length}";
        }

        // refresh spacings
        image.SetNativeSize();
        image.gameObject.SetActive(_currentTutorial.sprites.Length > 0);
        ReloadTutorialPanel();
    }

    private IEnumerator PageTimerCoroutine(float timePerPage)
    {
        timeSlider.value = 0;
        timeSlider.maxValue = timePerPage;
        float startTime = MusicManager.Instance.currentTimeInSeconds;
        while (true)
        {
            float time = MusicManager.Instance.currentTimeInSeconds - startTime;
            timeSlider.value = time;
            if (time >= timePerPage)
            {
                NextPage();
                timeSlider.value = 0;
                startTime = MusicManager.Instance.currentTimeInSeconds;
            }
            yield return null;
        }
    }

    private void ReloadTutorialPanel() // to prevent spacing lag
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform.GetChild(0).GetComponent<RectTransform>());
    }
}
