using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class WaveUI : MonoBehaviour
{
    [SerializeField] private Text waveText;
    [SerializeField] private Text enemiesRemainingText;
    [SerializeField] private GameObject waveBannerPanel;
    [SerializeField] private Text waveBannerText;

    private void Start()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStarted += HandleWaveStarted;
            WaveManager.Instance.OnEnemyCountChanged += HandleEnemyCountChanged;
            WaveManager.Instance.OnWaveCompleted += HandleWaveCompleted;
        }

        if (waveBannerPanel != null) waveBannerPanel.SetActive(false);
    }

    private void HandleWaveStarted(int wave, int totalEnemies)
    {
        if (waveText != null) waveText.text = $"WAVE {wave}";
        if (enemiesRemainingText != null) enemiesRemainingText.text = $"ENEMIES: {totalEnemies}";

        StartCoroutine(ShowBannerRoutine($"WAVE {wave}"));
    }

    private void HandleEnemyCountChanged(int remaining)
    {
        if (enemiesRemainingText != null) enemiesRemainingText.text = $"ENEMIES: {remaining}";
    }

    private void HandleWaveCompleted(int wave)
    {
        StartCoroutine(ShowBannerRoutine($"WAVE {wave} CLEARED!"));
    }

    private IEnumerator ShowBannerRoutine(string message)
    {
        if (waveBannerPanel != null && waveBannerText != null)
        {
            waveBannerText.text = message;
            waveBannerPanel.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            waveBannerPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStarted -= HandleWaveStarted;
            WaveManager.Instance.OnEnemyCountChanged -= HandleEnemyCountChanged;
            WaveManager.Instance.OnWaveCompleted -= HandleWaveCompleted;
        }
    }
}