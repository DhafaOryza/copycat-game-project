using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bertanggung jawab mencatat dan menyinkronkan objek puzzle yang menempati cell grid.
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

    /// <summary>
    /// Memindahkan registrasi objek dari cell lama ke cell baru secara bersih dan atomik.
    /// Menjamin tidak ada data occupancy lama yang tertinggal.
    /// </summary>
    public void UpdatePosition(PuzzleObject obj, Vector3Int fromCell, Vector3Int toCell)
    {
        if (occupiedCells.TryGetValue(fromCell, out var currentObj) && currentObj == obj)
        {
            occupiedCells.Remove(fromCell);
        }
        List<Vector3Int> staleKeys = null;
        foreach (var kvp in occupiedCells)
        {
            if (kvp.Value == obj && kvp.Key != toCell)
            {
                if (staleKeys == null) staleKeys = new List<Vector3Int>();
                staleKeys.Add(kvp.Key);
            }
        }

        if (staleKeys != null)
        {
            for (int i = 0; i < staleKeys.Count; i++)
            {
                occupiedCells.Remove(staleKeys[i]);
            }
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