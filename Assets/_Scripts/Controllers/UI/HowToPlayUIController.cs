using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HowToPlayUIController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text titleText, contentText;
    [SerializeField]
    private Image image;

    private void Start()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(FindAnyObjectByType<VerticalLayoutGroup>().GetComponent<RectTransform>()); // to prevent spacing lag
    }

    public void DisplayTitle(string title)
    {
        titleText.text = title;
    }

    public void DisplayContent(string content)
    {
        contentText.gameObject.SetActive(!string.IsNullOrEmpty(content)); // remove text if empty so there's more space for image
        contentText.text = content;
    }

    public void DisplayImage(Sprite sprite)
    {
        image.gameObject.SetActive(true);
        image.sprite = sprite;
    }

    public void HideImage()
    {
        image.gameObject.SetActive(false); // remove image if empty so there's more space for text
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
