using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameOverUI : MonoBehaviour
{
    [Header("Player Reference (No Tag)")]
    [Tooltip("Tarik objek Player ke sini. Jika kosong, otomatis diambil dari WaveManager.")]
    [SerializeField] private BaseEntity playerEntity;

    [Header("UI Elements")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text waveReachedText;
    [SerializeField] private Button restartButton;

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        // Ambil referensi Player dari WaveManager jika belum di-assign di Inspector
        if (playerEntity == null && WaveManager.Instance != null)
        {
            playerEntity = WaveManager.Instance.PlayerEntity;
        }

        if (playerEntity != null)
        {
            playerEntity.OnDeath += HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (waveReachedText != null && WaveManager.Instance != null)
            {
                waveReachedText.text = $"SURVIVED UNTIL WAVE {WaveManager.Instance.CurrentWave}";
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (playerEntity != null)
        {
            playerEntity.OnDeath -= HandlePlayerDeath;
        }
    }
}