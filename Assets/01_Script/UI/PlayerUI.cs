using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance { get; private set; }

    [Header("Subsystem UI Elements")]
    [SerializeField] private TableView _tableView;

    public TableView TableView => _tableView;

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
    /// Finds and initializes all UI subsystems. Called by GameManager.
    /// </summary>
    public void Initialize()
    {
        if (_tableView == null) _tableView = GetComponentInChildren<TableView>(true);

        if (_tableView != null) _tableView.Initialize();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}