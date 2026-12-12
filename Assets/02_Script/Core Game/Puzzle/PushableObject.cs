using System.Collections;
using UnityEngine;

/// <summary>
/// Objek Rock yang dapat didorong 1 cell ke arah dorongan Player.
/// Mewarisi PuzzleObject dengan sinkronisasi occupancy yang ketat.
/// </summary>
public class PushableObject : PuzzleObject
{
    [Header("Push Settings")]
    [Tooltip("Durasi interpolasi pergeseran rock dalam detik.")]
    [SerializeField] private float pushDuration = 0.12f;

    private bool isPushing = false;
    public bool IsPushing => isPushing;

    public override InteractionResult TryInteract(Vector3Int direction)
    {
        if (isPushing) return InteractionResult.Rejected;

        EnsureDependencies();

        if (gridManager == null || occupancyManager == null) return InteractionResult.Rejected;
        Vector3Int targetCell = currentCell + direction;

        bool isBlocked = !gridManager.IsInsideMap(targetCell) 
                        || gridManager.HasWallTile(targetCell) 
                        || occupancyManager.IsCellOccupied(targetCell);

        if (isBlocked) return InteractionResult.Blocked;

        StartCoroutine(PushRoutine(targetCell));
        return InteractionResult.Success;
    }

    private IEnumerator PushRoutine(Vector3Int targetCell)
    {
        isPushing = true;

        Vector3Int fromCell = currentCell;
        Vector3 startPos = transform.position;
        Vector3 targetPos = gridManager.GetCellCenterWorld(targetCell);
        float elapsed = 0f;

        while (elapsed < pushDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / pushDuration);
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        transform.position = targetPos;
        currentCell = targetCell;

        if (occupancyManager != null)
            occupancyManager.UpdatePosition(this, fromCell, targetCell);

        isPushing = false;
    }

    public override void ResetToInitialState()
    {
        StopAllCoroutines();
        isPushing = false;
        base.ResetToInitialState();
    }
}