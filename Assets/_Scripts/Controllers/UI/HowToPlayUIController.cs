using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Xasu.HighLevel;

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
        SetPage(0);

        // hide unused elements
        pageInfoContainer.gameObject.SetActive(data.pages.Length > 0);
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
        contentText.text = _currentTutorial.pages[index].content;
        image.sprite = _currentTutorial.pages[index].sprite;
        pageText.text = $"{index + 1}/{_currentTutorial.pages.Length}";
        previousButton.interactable = index != 0;
        nextButton.interactable = index != _currentTutorial.pages.Length - 1;
        image.SetNativeSize();
        Invoke(nameof(ReloadTutorialPanel), 0.3f);
        //ReloadTutorialPanel();

        // log tutorial selection
        if (SaveManager.Instance.XasuEnabled)
        {
            AccessibleTracker.Instance.Accessed(_currentTutorial.name.Replace(" ", "_")).WithContextExtension($"https://{SaveManager.Instance.IdentifierPlaceholder}/page", index);
        }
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
