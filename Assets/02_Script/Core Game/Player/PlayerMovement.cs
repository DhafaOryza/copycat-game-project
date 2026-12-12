using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur pergerakan Player berbasis grid 4 arah (Up, Down, Left, Right).
/// Terintegrasi langsung dengan PuzzleGridManager.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("Referensi ke PuzzleGridManager. Jika dikosongkan, akan otomatis mencari Instance.")]
    [SerializeField] private PuzzleGridManager gridManager;

    [Header("Movement Settings")]
    [Tooltip("Durasi perpindahan antar-cell dalam detik (semakin kecil, semakin cepat/snappy).")]
    [SerializeField] private float moveDuration = 0.12f;

    [Header("Visual (Optional)")]
    [Tooltip("SpriteRenderer Player untuk membalik arah hadap (Flip X).")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Status koordinat dan pergerakan
    private Vector3Int currentCell;
    private bool isMoving = false;

    public Vector3Int CurrentCell => currentCell;
    public bool IsMoving => isMoving;

    private void Start()
    {
        InitializeGridPosition();
    }

    private void Update()
    {
        // Cegah input baru jika Player masih dalam proses transisi gerak
        if (isMoving) return;

        HandleInput();
    }

    /// <summary>
    /// Menyelaraskan posisi awal GameObject ke tengah cell Tilemap terdekat.
    /// </summary>
    private void InitializeGridPosition()
    {
        if (gridManager == null)
        {
            gridManager = PuzzleGridManager.Instance;
            if (gridManager == null)
            {
                Debug.LogError("[PlayerMovement] PuzzleGridManager tidak ditemukan di scene!");
                return;
            }
        }

        // Tentukan cell awal berdasarkan posisi GameObject saat ini
        currentCell = gridManager.WorldToCell(transform.position);

        // Snap posisi GameObject tepat ke tengah cell tersebut
        transform.position = gridManager.GetCellCenterWorld(currentCell);
    }

    /// <summary>
    /// Membaca input keyboard dan menentukan arah langkah (4 arah kardinal).
    /// </summary>
    private void HandleInput()
    {
        Vector3Int direction = Vector3Int.zero;

        // Gunakan GetKeyDown untuk input per-langkah (diskrit), khas puzzle grid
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

        // Jika ada input arah, proses langkah
        if (direction != Vector3Int.zero)
        {
            TryMove(direction);
        }
    }

    /// <summary>
    /// Memvalidasi cell tujuan sebelum melakukan perpindahan.
    /// </summary>
    private void TryMove(Vector3Int direction)
    {
        Vector3Int targetCell = currentCell + direction;

        // 1. Validasi: Target harus berada di dalam arena (memiliki Ground Tile)
        if (!gridManager.IsInsideMap(targetCell))
        {
            return;
        }

        // 2. Validasi: Target tidak boleh terhalang oleh Wall Tile
        if (gridManager.HasWallTile(targetCell))
        {
            return;
        }

        // Jika valid, jalankan perpindahan
        StartCoroutine(MoveRoutine(targetCell));
    }

    /// <summary>
    /// Menggeser posisi Player ke cell tujuan secara smooth menggunakan interpolasi.
    /// </summary>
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

            // Interpolasi posisi
            transform.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
            yield return null;
        }

        // Pastikan posisi akhir tepat berada di tengah cell tujuan (snap)
        transform.position = targetWorldPos;
        currentCell = targetCell;

        isMoving = false;
    }

    /// <summary>
    /// Membalik arah hadap sprite horizontal.
    /// </summary>
    private void FlipSprite(bool flipX)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
        }
    }
}