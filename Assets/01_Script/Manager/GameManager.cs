using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private GameState _currentState = GameState.PLAYING;
    
    public GameState CurrentState => _currentState;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        _currentState = GameState.PLAYING;
    }

    /// <summary>
    /// Triggers the game over state and calls the UI to show the game over panel.
    /// </summary>
    public void GameOver()
    {
        if (_currentState == GameState.GAME_OVER) return;

        _currentState = GameState.GAME_OVER;
        
        if (PlayerUI.Instance != null)
        {
            PlayerUI.Instance.ShowGameOver();
        }
    }

    /// <summary>
    /// Restarts the current level by reloading the active scene.
    /// </summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}