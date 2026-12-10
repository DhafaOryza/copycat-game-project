using System.Collections.Generic;
using UnityEngine;

public class DodgePathCalculator : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;

    // 8 arah pergerakan grid (4 cardinal + 4 diagonal)
    private static readonly (int dx, int dy)[] EightDirections =
    {
        (0, 1),   // Atas
        (0, -1),  // Bawah
        (1, 0),   // Kanan
        (-1, 0),  // Kiri
        (1, 1),   // Kanan-Atas
        (1, -1),  // Kanan-Bawah
        (-1, 1),  // Kiri-Atas
        (-1, -1)  // Kiri-Bawah
    };

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
    }

    /// <summary>
    /// Menghitung tile tujuan terjauh yang valid pada 8 arah dari posisi Player.
    /// Berhenti saat menabrak batas grid, obstacle, atau entitas lain.
    /// </summary>
    public List<GridCoordinate> CalculateDodgeDestinations(GridCoordinate playerCoord, int range)
    {
        List<GridCoordinate> validDestinations = new List<GridCoordinate>();

        if (gridManager == null || occupancyManager == null || range < 1)
            return validDestinations;

        foreach (var dir in EightDirections)
        {
            GridCoordinate lastValidStep = playerCoord;
            bool foundAtLeastOneStep = false;

            for (int step = 1; step <= range; step++)
            {
                GridCoordinate checkCoord = new GridCoordinate(playerCoord.X + dir.dx * step, playerCoord.Y + dir.dy * step);

                // 1. Cek batas grid
                if (!gridManager.IsInsideGrid(checkCoord))
                    break;

                // 2. Cek obstacle / entitas (Player/Enemy lain)
                if (occupancyManager.IsTileOccupied(checkCoord))
                    break;

                // Tile valid, simpan sebagai tujuan terjauh sejauh ini
                lastValidStep = checkCoord;
                foundAtLeastOneStep = true;
            }

            // Jika langkah pertama sudah terhalang/keluar, arah ini tidak memiliki tujuan
            if (foundAtLeastOneStep)
            {
                validDestinations.Add(lastValidStep);
            }
        }

        return validDestinations;
    }
}