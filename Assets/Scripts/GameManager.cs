using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

/// <summary>
/// Tracks money, lives, wave, and level. Handles scene transitions for win/lose.
/// Survives scene loads.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int money = 200;
    public int lives = 20;
    public int currentWave = 0;
    public int currentLevel = 1;

    public UnityEvent onMoneyChanged;
    public UnityEvent onLivesChanged;
    public UnityEvent onWaveChanged;

    void Awake()
    {
        // Keep a single persistent instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddMoney(int amount)
    {
        money += amount;
        onMoneyChanged?.Invoke();
    }

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            onMoneyChanged?.Invoke();
            return true;
        }
        return false;
    }

    public void LoseLife(int amount = 1)
    {
        lives -= amount;
        onLivesChanged?.Invoke();
        if (lives <= 0) GameOver();
    }

    public void SetWave(int wave)
    {
        currentWave = wave;
        onWaveChanged?.Invoke();
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("DeathScreen");
    }

    public void Victory()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("VictoryScreen");
    }

    /// <summary>Resets values so a new run starts clean.</summary>
    public void ResetGame()
    {
        money = 200;
        lives = 20;
        currentLevel = 1;
        currentWave = 0;
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        ResetGame();
        SceneManager.LoadScene("TitleScreen");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }
}