using TMPro;
using UnityEngine;

public class StageUI : MonoBehaviour
{
    [Header("Data Source")]
    [SerializeField] private StageManager stageManager;

    [Header("UI Text References")]
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI enemiesRemainingText;

    private void Awake()
    {
        if (stageManager == null) stageManager = FindFirstObjectByType<StageManager>();
    }

    private void OnEnable()
    {
        if (stageManager != null)
        {
            stageManager.OnStageChanged += HandleStageChanged;
            stageManager.OnEnemyCountChanged += HandleEnemyCountChanged;
        }
    }

    private void OnDisable()
    {
        if (stageManager != null)
        {
            stageManager.OnStageChanged -= HandleStageChanged;
            stageManager.OnEnemyCountChanged -= HandleEnemyCountChanged;
        }
    }

    private void Start()
    {
        if (stageManager != null)
        {
            UpdateUI(stageManager.CurrentStage, stageManager.AliveEnemiesCount);
        }
    }

    private void HandleStageChanged(int currentStage, int aliveEnemies)
    {
        UpdateUI(currentStage, aliveEnemies);
    }

    private void HandleEnemyCountChanged(int aliveEnemies)
    {
        if (stageManager != null)
        {
            UpdateUI(stageManager.CurrentStage, aliveEnemies);
        }
    }

    private void UpdateUI(int stage, int enemiesRemaining)
    {
        if (stageText != null)
        {
            stageText.text = $"Stage: {stage}";
        }

        if (enemiesRemainingText != null)
        {
            enemiesRemainingText.text = $"Enemies Remaining: {enemiesRemaining}";
        }
    }
}