using TMPro;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
}
