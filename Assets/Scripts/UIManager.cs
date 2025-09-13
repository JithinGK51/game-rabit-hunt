using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject mainMenuPanel;
    public Button startButton;
    public Button settingsButton;
    public Button quitButton;
    
    [Header("Loading Screen")]
    public GameObject loadingPanel;
    public Slider loadingProgressBar;
    public Text loadingText;
    public Image loadingBackground;
    public GameObject loadingLogo;
    
    [Header("Game HUD")]
    public GameObject gameHUDPanel;
    public Text scoreText;
    public Text levelText;
    public Text ammoText;
    public Text weaponText;
    public Image crosshairImage;
    public GameObject weaponUI;
    
    [Header("Pause Menu")]
    public GameObject pausePanel;
    public Button resumeButton;
    public Button restartButton;
    public Button mainMenuButton;
    public Button settingsButtonPause;
    
    [Header("Game Over")]
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text finalLevelText;
    public Button restartButtonGameOver;
    public Button mainMenuButtonGameOver;
    
    [Header("Level Complete")]
    public GameObject levelCompletePanel;
    public Text levelCompleteText;
    public Text levelScoreText;
    public Text bonusText;
    public Button nextLevelButton;
    public Button mainMenuButtonLevelComplete;
    
    [Header("Settings")]
    public GameObject settingsPanel;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider mouseSensitivitySlider;
    public Toggle fullscreenToggle;
    public Button applyButton;
    public Button cancelButton;
    
    [Header("Mobile UI")]
    public GameObject mobileControlsPanel;
    public Joystick moveJoystick;
    public Joystick lookJoystick;
    public Button fireButton;
    public Button aimButton;
    public Button reloadButton;
    public Button weaponSwitchButton;
    
    [Header("Audio")]
    public AudioSource musicAudioSource;
    public AudioSource sfxAudioSource;
    public AudioClip buttonClickSound;
    public AudioClip menuOpenSound;
    public AudioClip menuCloseSound;
    
    // Private variables
    private bool isPaused = false;
    private bool isSettingsOpen = false;
    private GameManager gameManager;
    private PlayerController playerController;
    
    // Events
    public System.Action OnGameStarted;
    public System.Action OnGamePaused;
    public System.Action OnGameResumed;
    public System.Action OnSettingsChanged;
    
    private void Start()
    {
        InitializeUI();
        SetupEventListeners();
        ShowMainMenu();
    }
    
    private void InitializeUI()
    {
        // Get references
        gameManager = GameManager.Instance;
        playerController = FindObjectOfType<PlayerController>();
        
        // Setup audio sources
        if (musicAudioSource == null)
            musicAudioSource = gameObject.AddComponent<AudioSource>();
            
        if (sfxAudioSource == null)
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
            
        // Setup mobile controls
        #if UNITY_ANDROID || UNITY_IOS
            if (mobileControlsPanel != null)
                mobileControlsPanel.SetActive(true);
        #else
            if (mobileControlsPanel != null)
                mobileControlsPanel.SetActive(false);
        #endif
    }
    
    private void SetupEventListeners()
    {
        // Main menu buttons
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
        
        // Pause menu buttons
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);
            
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
            
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            
        if (settingsButtonPause != null)
            settingsButtonPause.onClick.AddListener(OpenSettings);
        
        // Game over buttons
        if (restartButtonGameOver != null)
            restartButtonGameOver.onClick.AddListener(RestartGame);
            
        if (mainMenuButtonGameOver != null)
            mainMenuButtonGameOver.onClick.AddListener(ReturnToMainMenu);
        
        // Level complete buttons
        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(NextLevel);
            
        if (mainMenuButtonLevelComplete != null)
            mainMenuButtonLevelComplete.onClick.AddListener(ReturnToMainMenu);
        
        // Settings buttons
        if (applyButton != null)
            applyButton.onClick.AddListener(ApplySettings);
            
        if (cancelButton != null)
            cancelButton.onClick.AddListener(CancelSettings);
        
        // Mobile controls
        if (fireButton != null)
            fireButton.onClick.AddListener(OnFireButtonPressed);
            
        if (aimButton != null)
            aimButton.onClick.AddListener(OnAimButtonPressed);
            
        if (reloadButton != null)
            reloadButton.onClick.AddListener(OnReloadButtonPressed);
            
        if (weaponSwitchButton != null)
            weaponSwitchButton.onClick.AddListener(OnWeaponSwitchPressed);
    }
    
    private void Update()
    {
        // Handle pause input
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
        
        // Update HUD
        UpdateHUD();
    }
    
    private void UpdateHUD()
    {
        if (gameManager == null || !gameHUDPanel.activeInHierarchy)
            return;
            
        // Update score
        if (scoreText != null)
            scoreText.text = "Score: " + gameManager.currentScore.ToString();
            
        // Update level
        if (levelText != null)
            levelText.text = "Level: " + gameManager.currentLevel.ToString();
            
        // Update ammo
        if (ammoText != null)
            ammoText.text = "Ammo: " + gameManager.ammoRemaining.ToString() + "/" + gameManager.maxAmmo.ToString();
            
        // Update weapon info
        if (weaponText != null && playerController != null)
        {
            Weapon currentWeapon = playerController.GetCurrentWeapon();
            if (currentWeapon != null)
            {
                weaponText.text = "Weapon: " + currentWeapon.weaponName;
            }
        }
    }
    
    public void ShowMainMenu()
    {
        HideAllPanels();
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
            
        PlaySound(menuOpenSound);
    }
    
    public void StartGame()
    {
        PlaySound(buttonClickSound);
        StartCoroutine(ShowLoadingScreen());
    }
    
    private IEnumerator ShowLoadingScreen()
    {
        HideAllPanels();
        
        if (loadingPanel != null)
            loadingPanel.SetActive(true);
            
        // Animate loading
        float loadingTime = 0f;
        float targetTime = 3f;
        
        while (loadingTime < targetTime)
        {
            loadingTime += Time.deltaTime;
            float progress = loadingTime / targetTime;
            
            if (loadingProgressBar != null)
                loadingProgressBar.value = progress;
                
            if (loadingText != null)
                loadingText.text = "Loading... " + Mathf.RoundToInt(progress * 100) + "%";
                
            yield return null;
        }
        
        // Start game
        if (gameManager != null)
        {
            gameManager.StartGame();
        }
        
        ShowGameHUD();
        OnGameStarted?.Invoke();
    }
    
    public void ShowGameHUD()
    {
        HideAllPanels();
        if (gameHUDPanel != null)
            gameHUDPanel.SetActive(true);
    }
    
    public void PauseGame()
    {
        if (isPaused)
            return;
            
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pausePanel != null)
            pausePanel.SetActive(true);
            
        PlaySound(menuOpenSound);
        OnGamePaused?.Invoke();
    }
    
    public void ResumeGame()
    {
        if (!isPaused)
            return;
            
        isPaused = false;
        Time.timeScale = 1f;
        
        if (pausePanel != null)
            pausePanel.SetActive(false);
            
        PlaySound(menuCloseSound);
        OnGameResumed?.Invoke();
    }
    
    public void RestartGame()
    {
        PlaySound(buttonClickSound);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void ReturnToMainMenu()
    {
        PlaySound(buttonClickSound);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    
    public void ShowGameOver(int finalScore, int finalLevel)
    {
        HideAllPanels();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
            
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + finalScore.ToString();
            
        if (finalLevelText != null)
            finalLevelText.text = "Level Reached: " + finalLevel.ToString();
            
        PlaySound(menuOpenSound);
    }
    
    public void ShowLevelComplete(int level, int score, int bonus)
    {
        HideAllPanels();
        
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
            
        if (levelCompleteText != null)
            levelCompleteText.text = "Level " + level + " Complete!";
            
        if (levelScoreText != null)
            levelScoreText.text = "Score: " + score.ToString();
            
        if (bonusText != null)
            bonusText.text = "Bonus: +" + bonus.ToString();
            
        PlaySound(menuOpenSound);
    }
    
    public void NextLevel()
    {
        PlaySound(buttonClickSound);
        
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
            
        if (gameManager != null)
        {
            gameManager.NextLevel();
        }
        
        ShowGameHUD();
    }
    
    public void OpenSettings()
    {
        PlaySound(buttonClickSound);
        
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
            
        LoadSettings();
        isSettingsOpen = true;
    }
    
    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
            
        isSettingsOpen = false;
    }
    
    private void LoadSettings()
    {
        // Load saved settings
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        float mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        
        // Apply to UI
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = musicVolume;
            
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = sfxVolume;
            
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.value = mouseSensitivity;
            
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = fullscreen;
    }
    
    public void ApplySettings()
    {
        PlaySound(buttonClickSound);
        
        // Get values from UI
        float musicVolume = musicVolumeSlider != null ? musicVolumeSlider.value : 1f;
        float sfxVolume = sfxVolumeSlider != null ? sfxVolumeSlider.value : 1f;
        float mouseSensitivity = mouseSensitivitySlider != null ? mouseSensitivitySlider.value : 2f;
        bool fullscreen = fullscreenToggle != null ? fullscreenToggle.isOn : true;
        
        // Apply settings
        if (musicAudioSource != null)
            musicAudioSource.volume = musicVolume;
            
        if (sfxAudioSource != null)
            sfxAudioSource.volume = sfxVolume;
            
        if (playerController != null)
            playerController.SetRotationSpeed(mouseSensitivity);
            
        Screen.fullScreen = fullscreen;
        
        // Save settings
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        
        CloseSettings();
        OnSettingsChanged?.Invoke();
    }
    
    public void CancelSettings()
    {
        PlaySound(buttonClickSound);
        LoadSettings(); // Reset to saved values
        CloseSettings();
    }
    
    private void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (gameHUDPanel != null) gameHUDPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }
    
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxAudioSource != null)
        {
            sfxAudioSource.PlayOneShot(clip);
        }
    }
    
    // Mobile control methods
    private void OnFireButtonPressed()
    {
        if (playerController != null)
        {
            playerController.FireWeapon();
        }
    }
    
    private void OnAimButtonPressed()
    {
        if (playerController != null)
        {
            playerController.ToggleAim();
        }
    }
    
    private void OnReloadButtonPressed()
    {
        if (playerController != null)
        {
            playerController.ReloadWeapon();
        }
    }
    
    private void OnWeaponSwitchPressed()
    {
        if (playerController != null)
        {
            int currentWeapon = playerController.currentWeaponIndex;
            int newWeapon = (currentWeapon + 1) % 2;
            playerController.SwitchWeapon(newWeapon);
        }
    }
    
    public void QuitGame()
    {
        PlaySound(buttonClickSound);
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    // Public methods for external access
    public void SetScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }
    
    public void SetLevel(int level)
    {
        if (levelText != null)
            levelText.text = "Level: " + level.ToString();
    }
    
    public void SetAmmo(int current, int max)
    {
        if (ammoText != null)
            ammoText.text = "Ammo: " + current.ToString() + "/" + max.ToString();
    }
    
    public void SetWeapon(string weaponName)
    {
        if (weaponText != null)
            weaponText.text = "Weapon: " + weaponName;
    }
    
    public bool IsPaused()
    {
        return isPaused;
    }
    
    public bool IsSettingsOpen()
    {
        return isSettingsOpen;
    }
}
