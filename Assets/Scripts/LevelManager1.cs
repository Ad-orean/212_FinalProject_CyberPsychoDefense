using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Levels")]
    public List<LevelData> levels = new List<LevelData>();
    public int currentLevelIndex = 0;

    [Header("References")]
    public WaveManager waveManager;
    public GameManager gameManager;

    private LevelData currentLevel;
    private int currentWaveIndex = 0;
    private bool levelActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
        LoadLevel(0);
    }

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Count)
        {
            Debug.Log("No more levels!");
            return;
        }

        currentLevelIndex = index;
        currentLevel = levels[index];
        currentWaveIndex = 0;
        levelActive = true;

        if (gameManager != null)
        {
            gameManager.money = currentLevel.startingMoney;
            gameManager.lives = currentLevel.startingLives;
            gameManager.SetWave(0);
            gameManager.onMoneyChanged?.Invoke();
            gameManager.onLivesChanged?.Invoke();
        }

        Debug.Log($"Loaded {currentLevel.levelName}");
    }

    public void StartNextWave()
    {
        if (!levelActive || currentLevel == null) return;
        if (currentWaveIndex >= currentLevel.waves.Count)
        {
            CompleteLevel();
            return;
        }

        var wave = currentLevel.waves[currentWaveIndex];
        if (waveManager != null)
        {
            waveManager.StartWave(wave.bloonCount, wave.spawnInterval, wave.bloonSpeed);
        }

        currentWaveIndex++;
        if (gameManager != null)
            gameManager.SetWave(currentWaveIndex);
    }

    public void CompleteLevel()
    {
        levelActive = false;
        Debug.Log($"{currentLevel.levelName} complete!");
        Invoke(nameof(LoadNextLevel), 2f);
    }

    void LoadNextLevel()
    {
        LoadLevel(currentLevelIndex + 1);
    }

    public void OnStartWaveButton()
    {
        StartNextWave();
    }
}
