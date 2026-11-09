using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private Slider focusBar;
    [SerializeField]
    private Button leaveButton;

    private void Start()
    {
        leaveButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.StopTrack();
            SceneManager.LoadScene("Settings"); // todo change scene to main menu or parametrize
        });

        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {gameController.Score}";
        focusBar.value = gameController.FocusLevel;
    }
}
