using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Manager References")]
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private PlayerUI _playerUI;

    private bool _hasInitialized;

    public RoundManager RoundManager => _roundManager;
    public PlayerUI PlayerUI => _playerUI;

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

        if (_playerUI == null) _playerUI = FindAnyObjectByType<PlayerUI>();

        // UI must subscribe to round events before the first turn starts
        if (_playerUI != null) _playerUI.Initialize();
        if (_roundManager != null) _roundManager.Initialize();
    }

    /// <summary>
    /// Runs a coroutine globally through the GameManager instance.
    /// </summary>
    public void RunCoroutine(IEnumerator coroutine) => StartCoroutine(coroutine);
}