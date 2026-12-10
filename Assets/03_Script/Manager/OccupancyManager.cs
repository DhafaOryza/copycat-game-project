using System.Collections.Generic;
using UnityEngine;

public class OccupancyManager : MonoBehaviour
{
    private readonly Dictionary<GridCoordinate, BaseEntity> occupancyMap = new();

    public bool IsTileOccupied(GridCoordinate coordinate) => occupancyMap.ContainsKey(coordinate);
    public BaseEntity GetEntityAt(GridCoordinate coordinate)
    {
        occupancyMap.TryGetValue(coordinate, out BaseEntity entity);
        return entity;
    }

    public bool Register(BaseEntity entity, GridCoordinate coordinate)
    {
        if (occupancyMap.ContainsKey(coordinate))
        {
            return false;
        }

        occupancyMap[coordinate] = entity;
        return true;
    }

    public void Unregister(GridCoordinate coordinate) => occupancyMap.Remove(coordinate);

    public void MoveEntity(BaseEntity entity, GridCoordinate from, GridCoordinate to)
    {
        if (occupancyMap.TryGetValue(from, out BaseEntity current) && current == entity)
        {
            occupancyMap.Remove(from);
        }

        occupancyMap[to] = entity;
    }
}