using System;
using UnityEngine;

/// <summary>
/// Bertanggung jawab melacak jumlah langkah pemain, menghitung sisa langkah,
/// dan memicu event saat batas langkah tercapai.
/// </summary>
public class MoveCounter : MonoBehaviour
{
    // Event ketika sisa langkah berubah (mengirimkan sisa langkah saat ini)
    public event Action<int> OnMoveCountChanged;

    // Event ketika sisa langkah mencapai angka 0
    public event Action OnMoveLimitReached;

    [Header("Configuration")]
    [Tooltip("Batas maksimal langkah yang diperbolehkan untuk level ini.")]
    [SerializeField] private int moveLimit = 20;

    [Header("Dependencies")]
    [Tooltip("Referensi ke PlayerMovement. Jika kosong, akan mencari di scene.")]
    [SerializeField] private PlayerMovement playerMovement;

    private int remainingMoves;
    private int movesUsed;

    public int RemainingMoves => remainingMoves;
    public int MoveLimit => moveLimit;
    public int MovesUsed => movesUsed;
    public bool HasMovesRemaining => remainingMoves > 0;

    public void Awake()
    {
        remainingMoves = moveLimit;
        movesUsed = 0;
    }

    private void Start()
    {
        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
            if (playerMovement == null)
                Debug.LogError("[MoveCounter] PlayerMovement tidak ditemukan!");
        }

        OnMoveCountChanged?.Invoke(remainingMoves);
    }

    private void OnEnable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnMoveCompleted -= HandleMoveCompleted;
            playerMovement.OnMoveCompleted += HandleMoveCompleted;
        }
            
    }
    private void OnDisable()
    {
        if (playerMovement != null)
            playerMovement.OnMoveCompleted -= HandleMoveCompleted;
    }

    private void HandleMoveCompleted()
    {
        if (remainingMoves <= 0) return;

        movesUsed++;
        remainingMoves = Mathf.Max(0, moveLimit - movesUsed);
        OnMoveCountChanged?.Invoke(remainingMoves);

        if (remainingMoves == 0)
        {
            Debug.Log("[MoveCounter] Move limit tercapai! (Remaining: 0)");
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