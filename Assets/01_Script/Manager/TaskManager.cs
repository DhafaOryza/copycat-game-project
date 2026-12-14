using System;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    private int _totalGenerators;
    private int _repairedGenerators;

    public int TotalGenerators => _totalGenerators;
    public int RepairedGenerators => _repairedGenerators;

    public event Action OnTaskUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Registers a new generator to the total count.
    /// </summary>
    public void RegisterGenerator()
    {
        _totalGenerators++;
        OnTaskUpdated?.Invoke();
    }

    /// <summary>
    /// Increments the repaired generator count and notifies the UI.
    /// </summary>
    public void ReportGeneratorRepaired()
    {
        _repairedGenerators++;
        OnTaskUpdated?.Invoke();

        if (_repairedGenerators >= _totalGenerators && _totalGenerators > 0)
        {
            Debug.Log("All generators repaired! Level Complete!");
        }
    }
}