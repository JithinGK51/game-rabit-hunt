using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int currentLevel = 1;
    public int currentScore = 0;
    public int ammoRemaining = 10;
    public int maxAmmo = 10;
    public bool isGamePaused = false;
    public bool isGameOver = false;
    
    [Header("Level Settings")]
    public int maxHandcraftedLevels = 10;
    public float baseRabbitSpeed = 2f;
    public float levelDifficultyMultiplier = 1.2f;
    
    [Header("UI References")]
    public Text scoreText;
    public Text levelText;
    public Text ammoText;
    public GameObject pauseMenu;
    public GameObject gameOverMenu;
    public GameObject levelCompleteMenu;
    public GameObject loadingScreen;
    
    [Header("Game Objects")]
    public GameObject player;
    public List<GameObject> rabbits;
    public GameObject currentWeapon;
    
    // Singleton pattern
    public static GameManager Instance { get; private set; }
    
    // Events
    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnLevelChanged;
    public System.Action<int> OnAmmoChanged;
    public System.Action OnGamePaused;
    public System.Action OnGameResumed;
    public System.Action OnGameOver;
    public System.Action OnLevelComplete;
    
    private void Awake()
    {
        // Singleton pattern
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
    
    private void Start()
    {
        InitializeGame();
    }
    
    private void InitializeGame()
    {
        currentScore = 0;
        currentLevel = 1;
        ammoRemaining = maxAmmo;
        isGamePaused = false;
        isGameOver = false;
        
        UpdateUI();
        SetupLevel(currentLevel);
    }
    
    public void StartGame()
    {
        loadingScreen.SetActive(true);
        StartCoroutine(LoadGameScene());
    }
    
    private IEnumerator LoadGameScene()
    {
        // Simulate loading
        yield return new WaitForSeconds(2f);
        
        loadingScreen.SetActive(false);
        SceneManager.LoadScene("GameScene");
        
        yield return new WaitForSeconds(0.5f);
        SetupLevel(currentLevel);
    }
    
    public void SetupLevel(int level)
    {
        currentLevel = level;
        ammoRemaining = CalculateAmmoForLevel(level);
        maxAmmo = ammoRemaining;
        
        // Spawn rabbits based on level
        SpawnRabbitsForLevel(level);
        
        // Update difficulty
        UpdateDifficulty(level);
        
        OnLevelChanged?.Invoke(level);
        UpdateUI();
    }
    
    private int CalculateAmmoForLevel(int level)
    {
        if (level <= 10)
        {
            // Handcrafted levels: decreasing ammo
            return Mathf.Max(5, 15 - level);
        }
        else
        {
            // Auto-generated levels: even less ammo
            return Mathf.Max(3, 8 - (level - 10) / 2);
        }
    }
    
    private void SpawnRabbitsForLevel(int level)
    {
        int rabbitCount = Mathf.Min(5 + level, 15); // Max 15 rabbits
        
        // Clear existing rabbits
        foreach (GameObject rabbit in rabbits)
        {
            if (rabbit != null)
                Destroy(rabbit);
        }
        rabbits.Clear();
        
        // Spawn new rabbits
        for (int i = 0; i < rabbitCount; i++)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition();
            GameObject rabbit = Instantiate(Resources.Load<GameObject>("Prefabs/Rabbit"), spawnPosition, Quaternion.identity);
            rabbits.Add(rabbit);
            
            // Set rabbit speed based on level
            RabbitBehavior rabbitBehavior = rabbit.GetComponent<RabbitBehavior>();
            if (rabbitBehavior != null)
            {
                rabbitBehavior.SetSpeed(baseRabbitSpeed * (1f + (level - 1) * 0.1f));
            }
        }
    }
    
    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(-50f, 50f);
        float z = Random.Range(-50f, 50f);
        return new Vector3(x, 0, z);
    }
    
    private void UpdateDifficulty(int level)
    {
        if (level > 10)
        {
            // Auto-generated level difficulty
            float difficultyMultiplier = 1f + (level - 10) * 0.2f;
            
            // Make rabbits faster
            baseRabbitSpeed *= difficultyMultiplier;
            
            // Add more obstacles and hiding spots
            GenerateRandomTerrain();
        }
    }
    
    private void GenerateRandomTerrain()
    {
        // Generate random trees, rocks, and bushes
        int obstacleCount = Random.Range(5, 15);
        
        for (int i = 0; i < obstacleCount; i++)
        {
            Vector3 position = GetRandomSpawnPosition();
            GameObject obstacle = Instantiate(Resources.Load<GameObject>("Prefabs/Tree"), position, Quaternion.identity);
        }
    }
    
    public void AddScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
        UpdateUI();
        
        // Check if all rabbits are eliminated
        CheckLevelComplete();
    }
    
    public void UseAmmo()
    {
        if (ammoRemaining > 0)
        {
            ammoRemaining--;
            OnAmmoChanged?.Invoke(ammoRemaining);
            UpdateUI();
            
            if (ammoRemaining <= 0)
            {
                CheckGameOver();
            }
        }
    }
    
    public void ReloadWeapon()
    {
        if (currentWeapon != null)
        {
            Weapon weapon = currentWeapon.GetComponent<Weapon>();
            if (weapon != null)
            {
                weapon.Reload();
            }
        }
    }
    
    private void CheckLevelComplete()
    {
        // Check if all rabbits are eliminated
        bool allRabbitsEliminated = true;
        foreach (GameObject rabbit in rabbits)
        {
            if (rabbit != null && rabbit.activeInHierarchy)
            {
                allRabbitsEliminated = false;
                break;
            }
        }
        
        if (allRabbitsEliminated)
        {
            CompleteLevel();
        }
    }
    
    private void CompleteLevel()
    {
        OnLevelComplete?.Invoke();
        levelCompleteMenu.SetActive(true);
        
        // Calculate bonus points
        int ammoBonus = ammoRemaining * 2;
        int perfectBonus = (ammoRemaining == maxAmmo) ? 10 : 0;
        
        AddScore(ammoBonus + perfectBonus);
    }
    
    public void NextLevel()
    {
        levelCompleteMenu.SetActive(false);
        currentLevel++;
        SetupLevel(currentLevel);
    }
    
    private void CheckGameOver()
    {
        if (ammoRemaining <= 0)
        {
            isGameOver = true;
            OnGameOver?.Invoke();
            gameOverMenu.SetActive(true);
        }
    }
    
    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        OnGamePaused?.Invoke();
    }
    
    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        OnGameResumed?.Invoke();
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore.ToString();
        
        if (levelText != null)
            levelText.text = "Level: " + currentLevel.ToString();
        
        if (ammoText != null)
            ammoText.text = "Ammo: " + ammoRemaining.ToString() + "/" + maxAmmo.ToString();
    }
    
    private void Update()
    {
        // Handle pause input
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isGamePaused)
                ResumeGame();
            else
                PauseGame();
        }
    }
}
