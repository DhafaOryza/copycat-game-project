using UnityEngine;

/// <summary>
/// Satu-satunya Singleton utama di project.
/// Pusat service locator dan referensi sub-manager.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Core Grid & Puzzle Managers")]
    [SerializeField] private PuzzleGridManager puzzleGridManager;
    [SerializeField] private PuzzleOccupancyManager puzzleOccupancyManager;
    [SerializeField] private PuzzleObjectResetManager puzzleObjectResetManager;
    [SerializeField] private MoveCounter moveCounter;

    [Header("Trap & Goal Systems")]
    [SerializeField] private TrapManager trapManager;
    [SerializeField] private GoalSystem goalSystem;

    [Header("Player Management")]
    [SerializeField] private PlayerSpawnManager playerSpawnManager;
    [SerializeField] private PlayerRespawnController playerRespawnController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[GameManager] Instance ganda terdeteksi pada {gameObject.name}. Menghancurkan duplikat.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    #region Public Properties

    public PuzzleGridManager GridManager => puzzleGridManager;
    public PuzzleOccupancyManager OccupancyManager => puzzleOccupancyManager;
    public PuzzleObjectResetManager ResetManager => puzzleObjectResetManager;
    public MoveCounter MoveCounter => moveCounter;
    public TrapManager TrapManager => trapManager;
    public GoalSystem GoalSystem => goalSystem;
    public PlayerSpawnManager SpawnManager => playerSpawnManager;
    public PlayerRespawnController RespawnController => playerRespawnController;

    #endregion
}