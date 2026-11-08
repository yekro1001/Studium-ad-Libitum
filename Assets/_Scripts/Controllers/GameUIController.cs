using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private Button leaveButton;

    private void Start()
    {
        leaveButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.StopTrack();
            SceneManager.LoadScene("Settings"); // todo change scene to main menu or parametrize
        });
    }

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
}
