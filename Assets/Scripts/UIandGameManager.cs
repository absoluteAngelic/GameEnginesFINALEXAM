using TMPro;
using UnityEngine;

public class UIandGameManager : Singleton<UIandGameManager>
{
    [SerializeField] GameObject loseScreen;
    [SerializeField] GameObject winScreen;
    [SerializeField] TextMeshProUGUI livesText;
    string livesStartingText;
    [SerializeField] TextMeshProUGUI scoreText;
    string scoreStartingText;

    public int score;
    public bool scoreDirty;
    public bool playerLivesDirty;

    void Start()
    {
        livesStartingText = livesText.text;
        scoreStartingText = scoreText.text;

        livesText.text = $"{livesStartingText}{PlayerController.Instance.lives}";
        scoreText.text = $"{scoreStartingText}0";
    }

    void Update()
    {
        if (EnemyGroupManager.Instance.enemyList.Count == 0)
        {
            Win();
        }

        if (playerLivesDirty)
        {
            playerLivesDirty = false;

            UpdateLivesText();

            if (PlayerController.Instance.lives <= 0)
            {
                Lose();
            }
        }

        if (scoreDirty)
        {
            UpdateScoreText();
        }
    }

    void UpdateLivesText()
    {
        livesText.text = $"{livesStartingText}{PlayerController.Instance.lives}";
    }

    void UpdateScoreText()
    {
        scoreText.text = $"{scoreStartingText}{score}";
    }

    public void Lose()
    {
        loseScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    void Win()
    {
        winScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RemoveLife()
    {
        livesText.text = $"{livesStartingText}{PlayerController.Instance.lives}";
    }
}
