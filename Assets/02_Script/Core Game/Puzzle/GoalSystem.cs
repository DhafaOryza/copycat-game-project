using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Mendeteksi penyelesaian puzzle ketika Player melangkah ke salah satu dari 4 cell kardinal
/// yang bersebelahan langsung dengan Flag (berbentuk cross +).
/// </summary>
public class GoalSystem : MonoBehaviour
{
    public event Action OnLevelCompleted;

    [Header("Dependencies")]
    [SerializeField] private PuzzleGridManager gridManager;
    [SerializeField] private PuzzleOccupancyManager occupancyManager;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Flag Target")]
    [Tooltip("Transform objek Flag sebagai pusat Goal.")]
    [SerializeField] private Transform flagTransform;

    [Header("Level Clear UI")]
    [Tooltip("Panel UI Level Clear yang akan diaktifkan saat pemain mencapai goal.")]
    [SerializeField] private GameObject levelClearUI;

    [Header("Visualization")]
    [Tooltip("Aktifkan untuk menampilkan preview highlight pada cell goal yang valid.")]
    [SerializeField] private bool showGoalHighlight = true;
    [SerializeField] private TileBase highlightTile;

    private Vector3Int flagCell;
    private readonly List<Vector3Int> validGoalCells = new List<Vector3Int>();
    private bool isLevelCompleted = false;

    public bool IsLevelCompleted => isLevelCompleted;
    public IReadOnlyList<Vector3Int> ValidGoalCells => validGoalCells;

    private readonly Vector3Int[] cardinalDirections = new Vector3Int[]
    {
        Vector3Int.up,
        Vector3Int.down,
        Vector3Int.left,
        Vector3Int.right
    };

    private void Start()
    {
        EnsureDependencies();

        if (levelClearUI != null)
        {
            levelClearUI.SetActive(false);
        }

        UpdateFlagCell();
        UpdateValidGoalCells();
    }

    private void EnsureDependencies()
    {
        if (GameManager.Instance != null)
        {
            if (gridManager == null) gridManager = GameManager.Instance.GridManager;
            if (occupancyManager == null) occupancyManager = GameManager.Instance.OccupancyManager;
        }

        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
    }

    public void UpdateFlagCell()
    {
        if (flagTransform != null && gridManager != null)
        {
            flagCell = gridManager.WorldToCell(flagTransform.position);
            flagTransform.position = gridManager.GetCellCenterWorld(flagCell);
        }
    }

    /// <summary>
    /// Menghitung ulang 4 kandidat cardinal di sekitar Flag.
    /// Dijalankan setiap kali occupancy berubah (batu didorong / dihancurkan).
    /// </summary>
    public void UpdateValidGoalCells()
    {
        EnsureDependencies();
        ClearHighlight();

        validGoalCells.Clear();

        if (flagTransform == null || gridManager == null) return;

        for (int i = 0; i < cardinalDirections.Length; i++)
        {
            Vector3Int candidate = flagCell + cardinalDirections[i];
            
            if (!gridManager.IsInsideMap(candidate)) continue;
            if (gridManager.HasWallTile(candidate)) continue;
            if (occupancyManager != null && occupancyManager.HasPuzzleObject(candidate)) continue;

            validGoalCells.Add(candidate);
        }

        ApplyHighlight();
    }

    /// <summary>
    /// Mengecek apakah suatu cell termasuk cell goal yang valid saat ini.
    /// </summary>
    public bool IsGoalCell(Vector3Int cell)
    {
        // Perbarui validasi terkini untuk memastikan occupancy paling akurat
        UpdateValidGoalCells();
        return validGoalCells.Contains(cell);
    }

    /// <summary>
    /// Mengaktifkan status Level Clear saat pemain mencapai goal.
    /// </summary>
    public void CompleteLevel()
    {
        if (isLevelCompleted) return;

        isLevelCompleted = true;
        Debug.Log("[GoalSystem] PUZZLE SOLVED! LEVEL CLEAR!");

        if (playerMovement != null)
            playerMovement.SetInputEnabled(false);

        if (levelClearUI != null)
            levelClearUI.SetActive(true);

        OnLevelCompleted?.Invoke();
    }

    private void ApplyHighlight()
    {
        if (!showGoalHighlight || gridManager == null || gridManager.HighlightTilemap == null || highlightTile == null) return;

        for (int i = 0; i < validGoalCells.Count; i++)
        {
            gridManager.HighlightTilemap.SetTile(validGoalCells[i], highlightTile);
        }
    }

    private void ClearHighlight()
    {
        if (gridManager == null || gridManager.HighlightTilemap == null) return;
        gridManager.HighlightTilemap.ClearAllTiles();
    }

    private void OnDrawGizmos()
    {
        if (flagTransform == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(flagTransform.position, 0.4f);

        Gizmos.color = Color.green;
        Vector3 center = flagTransform.position;
        Gizmos.DrawWireCube(center + Vector3.up, Vector3.one * 0.8f);
        Gizmos.DrawWireCube(center + Vector3.down, Vector3.one * 0.8f);
        Gizmos.DrawWireCube(center + Vector3.left, Vector3.one * 0.8f);
        Gizmos.DrawWireCube(center + Vector3.right, Vector3.one * 0.8f);
    }
}