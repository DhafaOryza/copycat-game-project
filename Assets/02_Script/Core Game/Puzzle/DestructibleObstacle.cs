using UnityEngine;

public class DestructibleObstacle : PuzzleObject
{
    public override InteractionResult TryInteract(Vector3Int direction)
    {
        EnsureDependencies();

        if (occupancyManager != null)
            occupancyManager.Unregister(currentCell);

        Destroy(gameObject);
        return InteractionResult.Success;
    }
}