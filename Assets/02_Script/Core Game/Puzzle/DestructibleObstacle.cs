using UnityEngine;

public class DestructibleObstacle : PuzzleObject
{
    public override InteractionResult TryInteract(Vector3Int direction)
    {
        EnsureDependencies();

        if (occupancyManager != null)
            occupancyManager.Unregister(currentCell);

        gameObject.SetActive(false);
        return InteractionResult.Success;
    }

    public override void ResetToInitialState()
    {
        base.ResetToInitialState();
    }
}