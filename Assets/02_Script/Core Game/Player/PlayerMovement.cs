using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur pergerakan Player berbasis grid 4 arah, interaksi objek, dan animasi Player Bump saat terhalang.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    public event Action OnPlayerActionCompleted;

    public event Action OnMoveCompleted
    {
        add => OnPlayerActionCompleted += value;
        remove => OnPlayerActionCompleted -= value;
    }

    [Header("Dependencies")]
    [SerializeField] private PuzzleGridManager gridManager;
    [SerializeField] private PuzzleOccupancyManager occupancyManager;

    [Header("Movement Settings")]
    [Tooltip("Durasi perpindahan antar-cell dalam detik.")]
    [SerializeField] private float moveDuration = 0.12f;

    [Header("Bump Settings")]
    [Tooltip("Jarak hentakan bump Player saat menabrak rintangan.")]
    [SerializeField] private float bumpDistance = 0.2f;

    [Tooltip("Total durasi animasi bump (maju lalu kembali).")]
    [SerializeField] private float bumpDuration = 0.10f;

    [Tooltip("Transform visual Player jika ingin animasi bump hanya menggeser visual child (opsional).")]
    [SerializeField] private Transform visualTransform;

    [Header("Visual (Optional)")]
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
        if (!isInputEnabled || isMoving) return;

        HandleInput();
    }

    public void SetInputEnabled(bool isEnabled)
    {
        isInputEnabled = isEnabled;
    }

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

        if (visualTransform != null)
            visualTransform.localPosition = Vector3.zero;
    }

    private void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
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
            ProcessAction(direction);
    }

    private void ProcessAction(Vector3Int direction)
    {
        EnsureDependencies();

        if (gridManager == null) return;

        Vector3Int targetCell = currentCell + direction;
        if (occupancyManager != null && occupancyManager.HasPuzzleObject(targetCell))
        {
            PuzzleObject puzzleObj = occupancyManager.GetPuzzleObjectAt(targetCell);
            if (puzzleObj != null)
            {
                InteractionResult result = puzzleObj.TryInteract(direction);

                switch (result)
                {
                    case InteractionResult.Success:
                        if (puzzleObj is PushableObject pushable)
                        {
                            StartCoroutine(WaitForPushRoutine(pushable));
                        }
                        else
                        {
                            OnPlayerActionCompleted?.Invoke();
                        }
                        return;

                    case InteractionResult.Blocked:
                        StartCoroutine(BumpRoutine(direction));
                        return;

                    case InteractionResult.Rejected:
                        return;
                }
            }
        }

        if (gridManager.HasWallTile(targetCell))
        {
            StartCoroutine(BumpRoutine(direction));
            return;
        }

        if (!gridManager.IsInsideMap(targetCell))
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

        OnPlayerActionCompleted?.Invoke();
    }

    /// <summary>
    /// Animasi hentakan Player ke arah penghalang lalu kembali ke posisi awal.
    /// </summary>
    private IEnumerator BumpRoutine(Vector3Int direction)
    {
        isMoving = true;

        bool useVisual = (visualTransform != null);
        Transform animTransform = useVisual ? visualTransform : transform;

        Vector3 originPos = useVisual ? Vector3.zero : gridManager.GetCellCenterWorld(currentCell);
        Vector3 bumpOffset = new Vector3(direction.x, direction.y, 0f) * bumpDistance;
        Vector3 targetBumpPos = originPos + bumpOffset;

        float halfDuration = bumpDuration * 0.5f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);

            if (useVisual)
                animTransform.localPosition = Vector3.Lerp(originPos, targetBumpPos, t);
            else
                animTransform.position = Vector3.Lerp(originPos, targetBumpPos, t);

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);

            if (useVisual)
                animTransform.localPosition = Vector3.Lerp(targetBumpPos, originPos, t);
            else
                animTransform.position = Vector3.Lerp(targetBumpPos, originPos, t);

            yield return null;
        }

        // Kunci posisi akhir tepat di titik awal (snap)
        if (useVisual)
            animTransform.localPosition = originPos;
        else
            animTransform.position = gridManager.GetCellCenterWorld(currentCell);

        isMoving = false;
        OnPlayerActionCompleted?.Invoke();
    }

    private IEnumerator WaitForPushRoutine(PushableObject pushable)
    {
        isMoving = true;

        yield return null;

        while (pushable != null && pushable.IsPushing)
        {
            yield return null;
        }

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