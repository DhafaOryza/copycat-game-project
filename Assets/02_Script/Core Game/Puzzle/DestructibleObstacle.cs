using UnityEngine;

public class DestructibleObstacle : PuzzleObject
{
    public override bool TryInteract(Vector3Int direction)
    {
        EnsureDependencies();

        if (occupancyManager != null)
            occupancyManager.Unregister(currentCell);

        Destroy(gameObject);
        return true;
    }
}