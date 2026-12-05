
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        PauseMenu,
        None
    }

    [Header("UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("In-Game UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject pauseMenu;

    private GameManager gameManager;

    void Start()
    {
        Time.timeScale = 1f;

        // Button listeners
        if (startButton)
            startButton.onClick.AddListener(StartGame);

        if (settingsButton)
            settingsButton.onClick.AddListener(OpenSettings);

        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);

        if (backButton)
            backButton.onClick.AddListener(BackButtonClicked);

        if (resumeButton)
            resumeButton.onClick.AddListener(ResumeGame);

        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(LoadMainMenu);

        // Lives UI
        gameManager = GameManager.Instance;

        if (livesText && gameManager != null)
        {
            UpdateLivesText(gameManager.lives);
            gameManager.OnLivesChanged.AddListener(UpdateLivesText);
        }

        // Make sure pause menu starts hidden
        if (pauseMenu)
            pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (!pauseMenu) return;

        // Press P to open or close pause menu
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        SetMenu(MenuType.PauseMenu);
    }

    private void ResumeGame()
    {
        SetMenu(MenuType.None);
        Debug.Log("RESUME BUTTON CLICKED");
    }

    private void OpenSettings()
    {
        SetMenu(MenuType.SettingsMenu);
    }

    private void BackButtonClicked()
    {
        SetMenu(MenuType.MainMenu);
    }

    private void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title");
    }

    private void UpdateLivesText(int lives)
    {
        if (livesText)
            livesText.text = $"Lives: {lives}";
    }

    private void QuitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetMenu(MenuType type)
    {
        if (mainMenu)
            mainMenu.SetActive(type == MenuType.MainMenu);

        if (settingsMenu)
            settingsMenu.SetActive(type == MenuType.SettingsMenu);

        if (pauseMenu)
            pauseMenu.SetActive(type == MenuType.PauseMenu);

        // Pause or resume the game
        Time.timeScale = type == MenuType.PauseMenu ? 0f : 1f;
    }

    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveListener(StartGame);

        if (settingsButton)
            settingsButton.onClick.RemoveListener(OpenSettings);

        if (quitButton)
            quitButton.onClick.RemoveListener(QuitButtonClicked);

        if (backButton)
            backButton.onClick.RemoveListener(BackButtonClicked);

        if (resumeButton)
            resumeButton.onClick.RemoveListener(ResumeGame);

        if (mainMenuButton)
            mainMenuButton.onClick.RemoveListener(LoadMainMenu);

        if (gameManager != null)
            gameManager.OnLivesChanged.RemoveListener(UpdateLivesText);
    }
}
