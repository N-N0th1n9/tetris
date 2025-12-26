using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject menuPanel;
    public GameObject gameOverPanel;
    public GameObject scoreUI;
    public GameObject gameField;

    public Spawner spawner;

    public bool IsGameOver { get; private set; }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        ShowMenu();
    }

    public void StartGame()
    {
        GameField.ClearGrid();
        Score.Instance.ResetScore();

        menuPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        scoreUI.SetActive(true);
        gameField.SetActive(true);

        spawner.enabled = true;
        spawner.SpawnNext();
    }
    public void GameOver()
    {
        if (IsGameOver) return; // защита от повторного вызова
        IsGameOver = true;


        if (spawner != null)
            spawner.enabled = false;

        // 1️ Сохраню финальный счёт до очистки поля
        if (Score.Instance != null && Score.Instance.finalScoreText != null)
        {
            Score.Instance.finalScoreText.text =
                $"Score: {Score.Instance.CurrentScore}";
        }

        // 2️ Очищаю игровое поле
        GameField.ClearGrid();

        // 3️ Скрываю игровое поле и HUD
        if (scoreUI != null)
            scoreUI.SetActive(false);

        if (gameField != null)
            gameField.SetActive(false);

        // 4️ Показывю меню Game Over
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        else
            Debug.LogError("GameOverPanel не привязан в GameManager");
    }

    void ShowMenu()
    {
        menuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        scoreUI.SetActive(false);
        gameField.SetActive(false);

        spawner.enabled = false;
    }
}
