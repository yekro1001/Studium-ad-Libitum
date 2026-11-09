using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [SerializeField]
    private GameController gameController;
    [SerializeField]
    private TMP_Text scoreText, comboText, maxComboText;
    [SerializeField]
    private Slider focusBar;
    [SerializeField]
    private Button endGameButton, leaveButton;
    [SerializeField]
    private GameObject endGamePanel;

    private void Start()
    {
        endGameButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.StopTrack();
            endGamePanel.SetActive(true);
        });
        leaveButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Settings"); // todo change scene to main menu or parametrize
        });

        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {gameController.Score}";
        comboText.text = $"C: {gameController.Combo}";
        maxComboText.text = $"MC: {gameController.MaxCombo}";
        focusBar.value = gameController.FocusLevel;
    }
}
