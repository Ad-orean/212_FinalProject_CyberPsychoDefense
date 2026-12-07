using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Loads levels, switches backgrounds/paths/camera color, and manages waves.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public List<LevelData> levels = new List<LevelData>();
    public int currentLevelIndex = 0;

    public WaveManager waveManager;
    public GameManager gameManager;

    [Header("Backgrounds")]
    public GameObject backgroundLevel1;
    public GameObject backgroundLevel2;
    public GameObject backgroundLevel3;

    [Header("Paths")]
    public GameObject pathLevel1;
    public GameObject pathLevel2;
    public GameObject pathLevel3;

    [Header("Camera Colors")]
    public Color cameraColorLevel1 = Color.black;
    public Color cameraColorLevel2 = Color.black;
    public Color cameraColorLevel3 = Color.black;

    private LevelData currentLevel;
    private int currentWaveIndex = 0;
    private bool levelActive = false;
    private Camera mainCam;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
        mainCam = Camera.main;

        currentLevelIndex = 0;
        LoadLevel(0);
    }

    public void LoadLevel(int index)
    {
        if (index >= levels.Count)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.Victory();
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
            gameManager.currentLevel = index + 1;
            gameManager.SetWave(0);
            gameManager.onMoneyChanged?.Invoke();
            gameManager.onLivesChanged?.Invoke();
        }

        // Enable only the matching background
        if (backgroundLevel1 != null) backgroundLevel1.SetActive(index == 0);
        if (backgroundLevel2 != null) backgroundLevel2.SetActive(index == 1);
        if (backgroundLevel3 != null) backgroundLevel3.SetActive(index == 2);

        // Enable only the matching path
        if (pathLevel1 != null) pathLevel1.SetActive(index == 0);
        if (pathLevel2 != null) pathLevel2.SetActive(index == 1);
        if (pathLevel3 != null) pathLevel3.SetActive(index == 2);

        UpdateWaveManagerPath(index);
        ClearTowers();

        // Update camera background color
        if (mainCam != null)
        {
            if (index == 0) mainCam.backgroundColor = cameraColorLevel1;
            else if (index == 1) mainCam.backgroundColor = cameraColorLevel2;
            else if (index == 2) mainCam.backgroundColor = cameraColorLevel3;
        }

        Debug.Log($"Loaded {currentLevel.levelName}");
    }

    void UpdateWaveManagerPath(int index)
    {
        if (waveManager == null) return;

        GameObject activePath = null;
        if (index == 0) activePath = pathLevel1;
        else if (index == 1) activePath = pathLevel2;
        else if (index == 2) activePath = pathLevel3;

        if (activePath != null)
        {
            Path pathScript = activePath.GetComponent<Path>();
            if (pathScript != null && pathScript.waypoints != null)
                waveManager.waypoints = pathScript.waypoints.ToArray();
        }
    }

    void ClearTowers()
    {
        GameObject[] towers = GameObject.FindGameObjectsWithTag("Tower");
        foreach (GameObject tower in towers)
            Destroy(tower);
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
            waveManager.StartWave(wave.bloonCount, wave.spawnInterval, wave.bloonSpeed, this);

        currentWaveIndex++;
        if (gameManager != null)
            gameManager.SetWave(currentWaveIndex);
    }

    public void OnWaveFinished()
    {
        if (currentLevel != null && currentWaveIndex >= currentLevel.waves.Count)
            CompleteLevel();
        else
            Debug.Log("Wave finished — ready for next wave");
    }

    void CompleteLevel()
    {
        levelActive = false;
        Debug.Log($"{currentLevel.levelName} complete!");
        Invoke(nameof(LoadNextLevel), 2f);
    }

    void LoadNextLevel()
    {
        LoadLevel(currentLevelIndex + 1);
    }

    public void OnStartWaveButton() => StartNextWave();
}