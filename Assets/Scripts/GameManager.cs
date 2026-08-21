using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    [SerializeField] private GameObject player;

    [Header("Checkpoint / Fall Detection")]
    [SerializeField] private float fallDistance = 8f;

    private Vector3 lastSafePosition;
    private bool hasCheckpoint = false;
    private float lowestAllowedY;

    [Header("Lives")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int lives = 3;

    [Header("Life UI")]
    [SerializeField] private GameObject heart1;
    [SerializeField] private GameObject heart2;
    [SerializeField] private GameObject heart3;

    [Header("Score UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;


    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
   
    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject playButton;

    private Rigidbody2D playerRb;

    private int score = 0;
    private int highScore = 0;

    private bool gameOver = false;
    private bool isPaused = false;
    private bool isRespawning = false;
    private bool gameStarted = false;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void Start()
    {
        Time.timeScale = 1f;

        gameOver = false;
        isPaused = false;
        isRespawning = false;
        gameStarted = false;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player == null)
        {
            Debug.LogError("GameManager: Player not found!");
            return;
        }

        playerRb = player.GetComponent<Rigidbody2D>();

        if (playerRb == null)
        {
            Debug.LogError("GameManager: Player needs Rigidbody2D!");
        }

        SetCheckpoint(player.transform.position);

        lives = Mathf.Clamp(lives, 1, maxLives);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseButton != null)
            pauseButton.SetActive(true);

        if (playButton != null)
            playButton.SetActive(false);

        UpdateAllUI();

        gameStarted = true;

        Debug.Log("GAME STARTED");
        Debug.Log("Initial Checkpoint: " + lastSafePosition);
    }

    private void Update()
    {
        if (!gameStarted || gameOver || isPaused || isRespawning || player == null)
            return;
        lowestAllowedY = lastSafePosition.y - fallDistance;

        if (player.transform.position.y < lowestAllowedY)
        {
            Debug.Log(
                "PLAYER FELL! Player Y = " +
                player.transform.position.y +
                " | Checkpoint Y = " +
                lastSafePosition.y
            );

            PlayerFell();
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        if (gameOver)
            return;

        lastSafePosition = position;
        hasCheckpoint = true;

        lowestAllowedY = lastSafePosition.y - fallDistance;

        Debug.Log("CHECKPOINT SAVED: " + lastSafePosition);
    }


    public Vector3 GetCheckpoint()
    {
        return lastSafePosition;
    }

    private void PlayerFell()
    {
        if (gameOver || isRespawning)
            return;

        Debug.Log("PLAYER FELL");

        LoseLife();
    }

    public void AddScore(int amount)
    {
        if (gameOver || amount <= 0)
            return;

        score += amount;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();

        Debug.Log("Score: " + score);
    }


    public int GetScore() => score;
    public int GetHighScore() => highScore;

    public void LoseLife()
    {
        if (gameOver || isPaused)
            return;

        isRespawning = true;

        lives--;

        if (lives < 0)
            lives = 0;

        Debug.Log("LIFE LOST! Lives Left: " + lives);

        UpdateLifeUI();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            RespawnPlayer();
        }
    }

    public void AddLife()
    {
        if (gameOver)
            return;

        if (lives >= maxLives)
        {
            Debug.Log("Lives already full.");
            return;
        }

        lives++;

        Debug.Log("LIFE ADDED! Lives: " + lives);

        UpdateLifeUI();
    }


    public int GetLives() => lives;

    private void RespawnPlayer()
    {
        if (player == null || !hasCheckpoint)
        {
            isRespawning = false;
            return;
        }

        Vector3 respawnPosition = lastSafePosition;
        CameraFollow camFollow = FindFirstObjectByType<CameraFollow>();
        if (camFollow != null)
        {
            camFollow.ResetCameraPosition(respawnPosition);
        }

        PlatformSpawner spawner = FindFirstObjectByType<PlatformSpawner>();
        if (spawner != null)
        {
            spawner.ResetSpawner(respawnPosition);
        }
        if (playerRb == null) playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
            playerRb.position = respawnPosition;
        }

        player.transform.position = respawnPosition;

        lowestAllowedY = lastSafePosition.y - fallDistance;

        CancelInvoke(nameof(AllowDeathAgain));
        Invoke(nameof(AllowDeathAgain), 1f);
    }


    private void AllowDeathAgain()
    {
        isRespawning = false;
        Debug.Log("PLAYER CAN DIE AGAIN");
    }

    private void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        isPaused = false;
        isRespawning = false;

        Time.timeScale = 0f;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (playButton != null)
            playButton.SetActive(false);

        UpdateAllUI();

        Debug.Log("GAME OVER");
        Debug.Log("Final Score: " + score);
        Debug.Log("High Score: " + highScore);
    }

    public void PauseGame()
    {
        if (gameOver || !gameStarted || isRespawning || isPaused)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pauseButton != null) pauseButton.SetActive(false);
        if (playButton != null) playButton.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(true);

        Debug.Log("GAME PAUSED");
    }


    public void ResumeGame()
    {
        if (gameOver)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (playButton != null) playButton.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);

        Debug.Log("GAME RESUMED");
    }


    private void OnApplicationFocus(bool hasFocus)
    {
        if (!gameStarted || gameOver) return;
        if (!hasFocus) AutoPause();
    }


    private void OnApplicationPause(bool pauseStatus)
    {
        if (!gameStarted || gameOver) return;
        if (pauseStatus) AutoPause();
    }


    private void AutoPause()
    {
        if (gameOver || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pauseButton != null) pauseButton.SetActive(false);
        if (playButton != null) playButton.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(true);

        Debug.Log("GAME AUTO-PAUSED");
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateAllUI()
    {
        UpdateLifeUI();
        UpdateScoreUI();
    }


    private void UpdateLifeUI()
    {
        if (heart1 != null) heart1.SetActive(lives >= 1);
        if (heart2 != null) heart2.SetActive(lives >= 2);
        if (heart3 != null) heart3.SetActive(lives >= 3);
    }


    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score : " + score;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "High Score : " + highScore;
        }
    }


    public bool IsGameOver() => gameOver;
    public bool IsPaused() => isPaused;
    public bool IsRespawning() => isRespawning;
}