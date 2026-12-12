using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Mengatur pergerakan Player berbasis grid 4 arah, penalti Trap, dan deteksi Goal.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    // Mengirimkan total biaya langkah yang dikonsumsi (1 normal, atau 2 jika menginjak Trap ON)
    public event Action<int> OnPlayerActionCompleted;

    [Header("Dependencies")]
    [SerializeField] private PuzzleGridManager gridManager;
    [SerializeField] private PuzzleOccupancyManager occupancyManager;
    [SerializeField] private TrapManager trapManager;
    [SerializeField] private GoalSystem goalSystem;

    [Header("Movement Settings")]
    [Tooltip("Durasi perpindahan antar-cell dalam detik.")]
    [SerializeField] private float moveDuration = 0.12f;

    [Header("Bump Settings")]
    [SerializeField] private float bumpDistance = 0.2f;
    [SerializeField] private float bumpDuration = 0.10f;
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
        {
            visualTransform.localPosition = Vector3.zero;
        }
    }

    private void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
            if (trapManager == null) trapManager = GameManager.Instance.TrapManager;
            if (goalSystem == null) goalSystem = GameManager.Instance.GoalSystem;
        }
    }

    private void HandleInput()
    {
        Vector3Int direction = Vector3Int.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) direction = Vector3Int.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) direction = Vector3Int.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) { direction = Vector3Int.left; FlipSprite(true); }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) { direction = Vector3Int.right; FlipSprite(false); }

        if (direction != Vector3Int.zero)
        {
            ProcessAction(direction);
        }
    }

    private void ProcessAction(Vector3Int direction)
    {
        EnsureDependencies();

        if (gridManager == null) return;

        Vector3Int targetCell = currentCell + direction;

        // 1. Interaksi Puzzle Object (Rock / Bone)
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
                            FinishAction(1);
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

        // 2. Menabrak Wall Tile
        if (gridManager.HasWallTile(targetCell))
        {
            StartCoroutine(BumpRoutine(direction));
            return;
        }

        // 3. Di luar map / void
        if (!gridManager.IsInsideMap(targetCell))
        {
            return;
        }

        // 4. Pergerakan Normal ke Cell Baru
        // Evaluasi apakah cell tujuan merupakan Trap yang sedang ON (Biaya = 2 Move)
        int stepCost = 1;
        if (trapManager != null && trapManager.IsTrapActiveAt(targetCell))
        {
            stepCost = 2;
        }

        StartCoroutine(MoveRoutine(targetCell, stepCost));
    }

    private IEnumerator MoveRoutine(Vector3Int targetCell, int stepCost)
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

        // Selesaikan aksi langkah
        FinishAction(stepCost);

        // Periksa apakah cell tujuan merupakan Goal yang valid
        if (goalSystem != null && goalSystem.IsGoalCell(currentCell))
        {
            goalSystem.CompleteLevel();
        }
    }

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
            if (useVisual) animTransform.localPosition = Vector3.Lerp(originPos, targetBumpPos, t);
            else animTransform.position = Vector3.Lerp(originPos, targetBumpPos, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            if (useVisual) animTransform.localPosition = Vector3.Lerp(targetBumpPos, originPos, t);
            else animTransform.position = Vector3.Lerp(targetBumpPos, originPos, t);
            yield return null;
        }

        if (useVisual) animTransform.localPosition = originPos;
        else animTransform.position = gridManager.GetCellCenterWorld(currentCell);

        isMoving = false;

        FinishAction(1);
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

        FinishAction(1);

        // Perbarui kandidat Goal setelah batu didorong
        if (goalSystem != null)
        {
            goalSystem.UpdateValidGoalCells();
        }
    }

    /// <summary>
    /// Memproses penyelesaian aksi, mengonsumsi langkah, dan mengganti fase trap secara atomik.
    /// </summary>
    private void FinishAction(int moveCost)
    {
        OnPlayerActionCompleted?.Invoke(moveCost);

        // Ganti fase Trap tepat 1 kali untuk setiap aksi yang mengonsumsi move
        if (trapManager != null)
        {
            trapManager.AdvancePhase();
        }
    }

    private void FlipSprite(bool flipX)
    {
        if (spriteRenderer != null) spriteRenderer.flipX = flipX;
    }
}