using System.Linq;
using TMPro;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HowToPlayUIController : MonoBehaviour
{
    [SerializeField]
    private RectTransform tutorialButtonsContainer, pageInfoContainer;
    [SerializeField]
    private TMP_Text titleText, contentText;
    [SerializeField]
    private Image image;
    [SerializeField]
    private Button previousButton, nextButton;
    [SerializeField]
    private TMP_Text pageText;
    [SerializeField]
    private Button tutorialButtonPrefab;

    private TutorialData _currentTutorial;
    private int _currentIndex;

    private void Start()
    {
        foreach (TutorialData data in Resources.LoadAll<TutorialData>("Tutorials").OrderBy(t => t.order))
        {
            Button button = Instantiate(tutorialButtonPrefab, tutorialButtonsContainer);
            button.GetComponentInChildren<TMP_Text>().text = data.name;
            button.onClick.AddListener(() => DisplayTutorial(data));
        }
        previousButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);
        ReloadTutorialPanel();
    }

    public void DisplayTutorial(TutorialData data)
    {
        // set values
        _currentTutorial = data;
        titleText.text = data.name;
        contentText.text = data.content;
        if (data.sprites.Length > 0)
        {
            SetPage(0);
        }

        // hide unused elements
        contentText.gameObject.SetActive(!string.IsNullOrEmpty(data.content));
        image.gameObject.SetActive(data.sprites.Length > 0);
        pageInfoContainer.gameObject.SetActive(data.sprites.Length > 0);
        ReloadTutorialPanel();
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
        image.sprite = _currentTutorial.sprites[index];
        pageText.text = $"{index + 1}/{_currentTutorial.sprites.Length}";
        previousButton.interactable = index != 0;
        nextButton.interactable = index != _currentTutorial.sprites.Length - 1;
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    private void ReloadTutorialPanel() // to prevent spacing lag
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(FindAnyObjectByType<VerticalLayoutGroup>().GetComponent<RectTransform>());
    }
}
