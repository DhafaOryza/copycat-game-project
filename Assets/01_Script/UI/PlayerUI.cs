using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance { get; private set; }

    [Header("Subsystem UI Elements")]
    [SerializeField] private OxygenUI _oxygenUI;

    [Header("Panels")]
    [SerializeField] private GameObject _gameOverPanel;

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
    }

    public void Initialize()
    {
        // Cari OxygenUI di dalam Canvas jika belum di-assign
        if (_oxygenUI == null) 
            _oxygenUI = GetComponentInChildren<OxygenUI>(true);

        // Inisialisasi Subsystem
        if (_oxygenUI != null) 
            _oxygenUI.Initialize();

        // Sembunyikan Game Over Panel di awal permainan
        if (_gameOverPanel != null) 
            _gameOverPanel.SetActive(false);
    }

    /// <summary>
    /// Dipanggil oleh GameManager saat player mati.
    /// </summary>
    public void ShowGameOver()
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Fungsi untuk me-restart level (bisa dipasang di Button GameOverPanel).
    /// </summary>
    public void RestartLevel()
    {
        // Pastikan waktu kembali normal sebelum reload scene
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}