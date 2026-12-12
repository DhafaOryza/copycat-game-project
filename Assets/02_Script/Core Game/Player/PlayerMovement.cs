using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur pergerakan Player berbasis grid 4 arah (Up, Down, Left, Right).
/// Terintegrasi dengan PuzzleGridManager, MoveCounter, dan sistem Respawn.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    public event Action OnMoveCompleted;

    [Header("Dependencies")]
    [Tooltip("Referensi ke PuzzleGridManager. Jika dikosongkan, akan otomatis mencari Instance.")]
    [SerializeField] private PuzzleGridManager gridManager;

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
        if (gridManager == null)
            gridManager = PuzzleGridManager.Instance;
    }

    private void Update()
    {
        // Tolak pembacaan input jika input sedang dinonaktifkan (freeze) atau Player sedang dalam transisi gerak
        if (!isInputEnabled || isMoving) return;

        HandleInput();
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan kontrol input Player.
    /// </summary>
    public void SetInputEnabled(bool isEnabled)
    {
        isInputEnabled = isEnabled;
    }

    /// <summary>
    /// Memindahkan Player secara paksa ke posisi koordinat tertentu dan menyelaraskannya ke tengah cell.
    /// Tidak memicu event OnMoveCompleted dan tidak dihitung sebagai langkah.
    /// </summary>
    public void TeleportTo(Vector3 worldPosition)
    {
        EnsureGridManager();

        // Hentikan proses gerak berjalan jika ada
        StopAllCoroutines();
        isMoving = false;

        currentCell = gridManager.WorldToCell(worldPosition);
        transform.position = gridManager.GetCellCenterWorld(currentCell);
    }

    private void EnsureGridManager()
    {
        if (gridManager == null)
        {
            gridManager = PuzzleGridManager.Instance != null 
                ? PuzzleGridManager.Instance 
                : FindAnyObjectByType<PuzzleGridManager>();
        }
    }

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
            TryMove(direction);
        }
    }

    private void TryMove(Vector3Int direction)
    {
        EnsureGridManager();

        Vector3Int targetCell = currentCell + direction;

        // Validasi boundary dan tembok
        if (!gridManager.IsInsideMap(targetCell) || gridManager.HasWallTile(targetCell))
            return;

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
        OnMoveCompleted?.Invoke();
    }

    private void FlipSprite(bool flipX)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
        }
    }
}