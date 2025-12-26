using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Score : MonoBehaviour
{
    public static Score Instance;

    public TMP_Text scoreText;
    public TMP_Text finalScoreText;

    private int level = 1;
    private int totalLinesCleared = 0;
    public int CurrentLevel => level;

    private int score = 0;

    //геттер чтобы после конца игры сохранять score
    public int CurrentScore => score;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddScore(int linesCleared)
    {
        //1 линия - 100, 2  300, 3 = 500, 4 = 800
        int[] points = { 0, 100, 300, 500, 800 };

        if (linesCleared > 0 && linesCleared <= 4)
            score += points[linesCleared];

        totalLinesCleared += linesCleared;

        // каждые 10 линий новый уровень (выше скорость)
        level = totalLinesCleared / 10 + 1;

        UpdateUI();
    }

    public void ResetScore()
    {
        score = 0;
        level = 1;
        totalLinesCleared = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (finalScoreText != null)
            finalScoreText.text = $"Score: {score}";
    }

    public void UpdateFinalScore()
    {
        if (finalScoreText != null)
            finalScoreText.text = $"Score: {score}";
    }
}
