using UnityEngine;
using TMPro;

public class TaskUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _taskText;

    private void Start()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskUpdated += UpdateUI;
            UpdateUI(); // Initial update
        }
    }

    private void OnDestroy()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskUpdated -= UpdateUI;
        }
    }

    private void UpdateUI()
    {
        if (_taskText != null && TaskManager.Instance != null)
        {
            _taskText.text = $"Generators: {TaskManager.Instance.RepairedGenerators} / {TaskManager.Instance.TotalGenerators}";
        }
    }
}