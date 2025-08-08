using UnityEngine;
using TMPro;

public class ScoreDisplayManagerTMP : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    public GameController gameController;

    private int highScore = 0;
    private int score = 0;

    void Start()
    {
        // Load high score from persistent storage
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        score = 0;
        UpdateScoreDisplay();
    }

    void Update()
    {
        int currentXP = GameController.playerXP;

        // Update high score if player beats it
        if (currentXP > highScore)
        {
            highScore = currentXP;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        UpdateScoreDisplay();
        if (gameController.Screen == "running")
        {
            score = GameController.playerXP;
            UpdateScoreDisplay();
        }
    }

    void UpdateScoreDisplay()
    {
        scoreText.text = $"Score: {score}";
        highScoreText.text = $"High Score: {highScore}";
    }
}
