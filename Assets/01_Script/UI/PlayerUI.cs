using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Add this for TextMeshPro

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance { get; private set; }

    [Header("References")]
    [SerializeField] private OxygenUI _oxygenUI;
    [SerializeField] private GameObject _gameOverPanel;
    
    [Header("Health UI")]
    [SerializeField] private TextMeshProUGUI _healthText; // Assign a TextMeshProUGUI here

    private EntityPlayer _player;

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
        Initialize();
        _player = FindFirstObjectByType<EntityPlayer>();
    }

    private void Update()
    {
        if (_player != null && _healthText != null)
        {
            _healthText.text = $"HP: {_player.CurrentHealth} / {_player.MaxHealth}";
        }
    }

    /// <summary>
    /// Initializes UI subsystems dynamically.
    /// </summary>
    public void Initialize()
    {
        if (_oxygenUI == null) 
            _oxygenUI = GetComponentInChildren<OxygenUI>(true);

        if (_oxygenUI != null) 
            _oxygenUI.Initialize();

        if (_gameOverPanel != null) 
            _gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}