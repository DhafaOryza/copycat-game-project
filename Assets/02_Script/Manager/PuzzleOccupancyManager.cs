using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bertanggung jawab mencatat objek puzzle yang menempati cell grid.
/// Komponen biasa tanpa Singleton (diakses melalui GameManager.Instance.OccupancyManager).
/// </summary>
public class PuzzleOccupancyManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerMovement playerMovement;

    private readonly Dictionary<Vector3Int, PuzzleObject> occupiedCells = new Dictionary<Vector3Int, PuzzleObject>();

    private void Start()
    {
        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
    }

    public bool Register(PuzzleObject obj, Vector3Int cell)
    {
        if (occupiedCells.ContainsKey(cell))
        {
            Debug.LogWarning($"[PuzzleOccupancyManager] Cell {cell} sudah ditempati oleh {occupiedCells[cell].name}!");
            return false;
        }

        occupiedCells[cell] = obj;
        return true;
    }

    public void Unregister(Vector3Int cell)
    {
        if (occupiedCells.ContainsKey(cell))
        {
            occupiedCells.Remove(cell);
        }
    }

    public void UpdatePosition(PuzzleObject obj, Vector3Int fromCell, Vector3Int toCell)
    {
        if (occupiedCells.TryGetValue(fromCell, out var currentObj) && currentObj == obj)
        {
            occupiedCells.Remove(fromCell);
        }

        occupiedCells[toCell] = obj;
    }

    public bool IsCellOccupied(Vector3Int cell)
    {
        if (occupiedCells.ContainsKey(cell)) return true;

        if (playerMovement != null && playerMovement.CurrentCell == cell)
        {
            return true;
        }

        return false;
    }

    public bool HasPuzzleObject(Vector3Int cell)
    {
        return occupiedCells.ContainsKey(cell);
    }

    public PuzzleObject GetPuzzleObjectAt(Vector3Int cell)
    {
        occupiedCells.TryGetValue(cell, out var obj);
        return obj;
    }
}