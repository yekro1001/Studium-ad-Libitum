using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

public class HowToPlayUIController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text titleText, contentText;
    [SerializeField]
    private Image image;

    private void Start()
    {
        ReloadTutorialPanel();
    }

    public void DisplayTutorial(TutorialData data)
    {
        // set values
        titleText.text = data.name;
        contentText.text = data.content;
        if (data.hasImage)
        {
            image.sprite = data.sprite;
        }

        // hide unused elements
        contentText.gameObject.SetActive(!string.IsNullOrEmpty(data.content));
        image.gameObject.SetActive(data.hasImage);
        ReloadTutorialPanel();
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
