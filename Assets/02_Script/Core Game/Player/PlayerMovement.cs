using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur pergerakan Player berbasis grid 4 arah (Up, Down, Left, Right)
/// dan menangani interaksi dengan objek puzzle.
/// Mengambil dependensi dari Inspector atau GameManager.Instance.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    // Event aksi berhasil (melangkah, mendorong batu, atau menghancurkan rintangan)
    public event Action OnPlayerActionCompleted;

    // Alias kompatibilitas jika ada sistem yang mendengarkan OnMoveCompleted
    public event Action OnMoveCompleted
    {
        add => OnPlayerActionCompleted += value;
        remove => OnPlayerActionCompleted -= value;
    }

    [Header("Dependencies")]
    [Tooltip("Referensi ke PuzzleGridManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private PuzzleGridManager gridManager;

    [Tooltip("Referensi ke PuzzleOccupancyManager. Jika kosong, akan mengambil dari GameManager.")]
    [SerializeField] private PuzzleOccupancyManager occupancyManager;

    [Header("Movement Settings")]
    [Tooltip("Durasi perpindahan antar-cell dalam detik.")]
    [SerializeField] private float moveDuration = 0.12f;

    [Header("Visual (Optional)")]
    [Tooltip("SpriteRenderer Player untuk membalik arah hadap (Flip X).")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector3Int currentCell;
    private bool isMoving = false;
    private bool isInputEnabled = true;

    public Vector3Int CurrentCell => currentCell;
    public bool IsMoving => isMoving;
    public bool IsInputEnabled => isInputEnabled;

    private void Awake()
    {
        EnsureDependencies();
    }

    private void Update()
    {
        // Tolak input jika Player sedang freeze atau sedang dalam proses perpindahan
        if (!isInputEnabled || isMoving) return;

        HandleInput();
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan input kontrol pemain (digunakan saat freeze/respawn).
    /// </summary>
    public void SetInputEnabled(bool isEnabled)
    {
        isInputEnabled = isEnabled;
    }

    /// <summary>
    /// Memindahkan Player secara instan ke posisi tertentu tanpa interpolasi.
    /// Tidak memicu event OnPlayerActionCompleted dan tidak mengurangi counter langkah.
    /// </summary>
    public void TeleportTo(Vector3 worldPosition)
    {
        EnsureDependencies();

        StopAllCoroutines();
        isMoving = false;

        if (gridManager != null)
        {
            currentCell = gridManager.WorldToCell(worldPosition);
            transform.position = gridManager.GetCellCenterWorld(currentCell);
        }
        else
        {
            transform.position = worldPosition;
        }
    }

    /// <summary>
    /// Menjamin dependensi manager terisi, baik via Inspector maupun GameManager.
    /// </summary>
    private void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
        }
    }

    /// <summary>
    /// Membaca input keyboard diskrit 4 arah kardinal.
    /// </summary>
    private void HandleInput()
    {
        Vector3Int direction = Vector3Int.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            direction = Vector3Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            direction = Vector3Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            direction = Vector3Int.left;
            FlipSprite(true);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            direction = Vector3Int.right;
            FlipSprite(false);
        }

        if (direction != Vector3Int.zero)
        {
            ProcessAction(direction);
        }
    }

    /// <summary>
    /// Memproses aksi: interaksi dengan objek puzzle atau melangkah ke cell kosong.
    /// </summary>
    private void ProcessAction(Vector3Int direction)
    {
        EnsureDependencies();

        if (gridManager == null)
        {
            Debug.LogError("[PlayerMovement] GridManager belum terhubung!");
            return;
        }

        Vector3Int targetCell = currentCell + direction;

        // 1. Cek apakah cell tujuan ditempati oleh objek puzzle (Rock / Bone)
        if (occupancyManager != null && occupancyManager.HasPuzzleObject(targetCell))
        {
            PuzzleObject puzzleObj = occupancyManager.GetPuzzleObjectAt(targetCell);
            if (puzzleObj != null)
            {
                bool success = puzzleObj.TryInteract(direction);
                if (success)
                {
                    // Player tetap diam di tempat, beri jeda singkat lalu konsumsi 1 langkah
                    StartCoroutine(ActionDelayRoutine(moveDuration));
                }
                return;
            }
        }

        // 2. Validasi boundary map dan wall tile
        if (!gridManager.IsInsideMap(targetCell) || gridManager.HasWallTile(targetCell))
        {
            return;
        }

        // 3. Jalankan perpindahan ke cell target
        StartCoroutine(MoveRoutine(targetCell));
    }

    private IEnumerator MoveRoutine(Vector3Int targetCell)
    {
        isMoving = true;

        Vector3 startWorldPos = transform.position;
        Vector3 targetWorldPos = gridManager.GetCellCenterWorld(targetCell);
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            transform.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
            yield return null;
        }

        transform.position = targetWorldPos;
        currentCell = targetCell;
        isMoving = false;

        // Picu event bahwa langkah berhasil diselesaikan
        OnPlayerActionCompleted?.Invoke();
    }

    private IEnumerator ActionDelayRoutine(float duration)
    {
        isMoving = true;
        yield return new WaitForSeconds(duration);
        isMoving = false;

        OnPlayerActionCompleted?.Invoke();
    }

    private void FlipSprite(bool flipX)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
        }
    }
}