using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreDisplay;
    [SerializeField] private TMP_Text highScoreDisplay;

    private int score = 0;
    private int highScore = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void Start()
    {
        UpdateUI();
    }

    // =========================================================
    // ADD SCORE
    // =========================================================

    public void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        score += amount;

        Debug.Log("Score: " + score);

        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    // =========================================================
    // UPDATE UI
    // =========================================================

    private void UpdateUI()
    {
        if (scoreDisplay != null)
            scoreDisplay.text = "Score : " + score;

        if (highScoreDisplay != null)
            highScoreDisplay.text = "High Score : " + highScore;
    }

    // =========================================================
    // GET SCORE
    // =========================================================

    public int GetScore()
    {
        return score;
    }

    public int GetHighScore()
    {
        return highScore;
    }
}