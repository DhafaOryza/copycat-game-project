using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance { get; private set; }

    [Header("Subsystem UI Elements")]
    [SerializeField] private TableView _tableView;
    [SerializeField] private CardHandUI _cardHandUI;
    [SerializeField] private EnemyView _enemyView;

    public TableView TableView => _tableView;
    public CardHandUI CardHandUI => _cardHandUI;
    public EnemyView EnemyView => _enemyView;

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

        if (_cardHandUI == null) _cardHandUI = GetComponentInChildren<CardHandUI>(true);

        if (_enemyView == null) _enemyView = GetComponentInChildren<EnemyView>(true);

        if (_enemyView != null) _enemyView.Initialize();
        if (_tableView != null) _tableView.Initialize();
        if (_cardHandUI != null) _cardHandUI.Initialize();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}