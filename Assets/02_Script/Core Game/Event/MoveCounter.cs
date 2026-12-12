using System;
using UnityEngine;

/// <summary>
/// Bertanggung jawab melacak jumlah langkah pemain dengan dukungan biaya aksi dinamis (misal penalti Trap).
/// </summary>
public class MoveCounter : MonoBehaviour
{
    public event Action<int> OnMoveCountChanged;
    public event Action OnMoveLimitReached;

    [Header("Configuration")]
    [SerializeField] private int moveLimit = 20;

    [Header("Dependencies")]
    [SerializeField] private PlayerMovement playerMovement;

    private int remainingMoves;
    private int movesUsed;

    public int RemainingMoves => remainingMoves;
    public int MoveLimit => moveLimit;
    public int MovesUsed => movesUsed;
    public bool HasMovesRemaining => remainingMoves > 0;

    private void Awake()
    {
        remainingMoves = moveLimit;
        movesUsed = 0;
    }

    private void Start()
    {
        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }

        OnMoveCountChanged?.Invoke(remainingMoves);
    }

    private void OnEnable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnPlayerActionCompleted -= HandleActionCompleted;
            playerMovement.OnPlayerActionCompleted += HandleActionCompleted;
        }
    }

    private void OnDisable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnPlayerActionCompleted -= HandleActionCompleted;
        }
    }

    private void HandleActionCompleted(int cost)
    {
        if (remainingMoves <= 0) return;

        movesUsed += cost;
        remainingMoves = Mathf.Max(0, moveLimit - movesUsed);

        OnMoveCountChanged?.Invoke(remainingMoves);

        if (remainingMoves == 0)
        {
            Debug.Log("[MoveCounter] Batas langkah tercapai! (Remaining: 0)");
            OnMoveLimitReached?.Invoke();
        }
    }

    public void ResetCounter()
    {
        movesUsed = 0;
        remainingMoves = moveLimit;
        OnMoveCountChanged?.Invoke(remainingMoves);
    }
}