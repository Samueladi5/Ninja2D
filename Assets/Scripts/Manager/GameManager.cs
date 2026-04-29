using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class GameManager : Controller<GameManager>
{
    public enum GameState { MainMenu, Playing, GameOver, GameWin }
    public GameState currentState;

    [Header("UI Panel Containers")]
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;
    public GameObject gameWinPanel;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button restartDieButton;
    [SerializeField] private Button restartWinButton;

    //game Manager


    private void Start()
    {
        ShowMainMenu();
        InitButton();
    }

    private void InitButton()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        if (restartDieButton != null)
            restartDieButton.onClick.AddListener(RestartGame);
        if (restartWinButton != null)
            restartWinButton.onClick.AddListener(RestartGame);
    }

    public void ShowMainMenu()
    {
        currentState = GameState.MainMenu;
        Time.timeScale = 0f; 

        mainMenuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        gameWinPanel.SetActive(false);
    }

    public void StartGame()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f; 

        mainMenuPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (currentState == GameState.GameOver) return; 

        currentState = GameState.GameOver;
        gameOverPanel.SetActive(true);

        // Opsional: Time.timeScale = 0f; 
    }

    public void GameWin()
    {
        if (currentState == GameState.GameWin) return;

        currentState = GameState.GameWin;
        Time.timeScale = 0f; 
        gameWinPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}