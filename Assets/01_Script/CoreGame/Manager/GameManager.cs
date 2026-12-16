using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Manager References")]
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private TableView _tableView;

    private bool _hasInitialized;

    public RoundManager RoundManager => _roundManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Start()
    {
        UpdateStageData();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // A duplicate is only destroyed at the end of the frame, so it must be ignored here
        if (Instance != this) return;

        _hasInitialized = false;
        UpdateStageData();
    }

    /// <summary>
    /// Finds and initializes all core managers when a scene is loaded.
    /// </summary>
    private void UpdateStageData()
    {
        if (_hasInitialized) return;
        _hasInitialized = true;

        if (_roundManager == null) _roundManager = FindAnyObjectByType<RoundManager>();
        if (_tableView == null) _tableView = FindAnyObjectByType<TableView>();
        
        if (_tableView != null) _tableView.Initialize();
        if (_roundManager != null) _roundManager.Initialize();
    }

    /// <summary>
    /// Runs a coroutine globally through the GameManager instance.
    /// </summary>
    public void RunCoroutine(IEnumerator coroutine) => StartCoroutine(coroutine);
}