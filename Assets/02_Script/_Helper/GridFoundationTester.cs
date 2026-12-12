using UnityEngine;

/// <summary>
/// Script pengujian otomatis untuk memverifikasi fungsi PuzzleGridManager.
/// Berjalan satu kali saat Start() atau melalui klik kanan Context Menu di Inspector.
/// </summary>
public class GridFoundationTester : MonoBehaviour
{
    [SerializeField] private PuzzleGridManager gridManager;
    [SerializeField] private Vector3Int testCell = Vector3Int.zero;

    private void Start()
    {
        RunTest();
    }

    [ContextMenu("Run Grid Test")]
    public void RunTest()
    {
        if (gridManager == null)
        {
            gridManager = FindAnyObjectByType<PuzzleGridManager>();
            if (gridManager == null)
            {
                Debug.LogError("[GridFoundationTester] PuzzleGridManager tidak ditemukan di scene!");
                return;
            }
        }

        Debug.Log("==== [START GRID FOUNDATION TEST] ====");

        // Test 1: Cell ke World Center
        Vector3 worldCenter = gridManager.GetCellCenterWorld(testCell);
        Debug.Log($"1. GetCellCenterWorld untuk cell {testCell} -> {worldCenter}");

        // Test 2: World Center kembali ke Cell
        Vector3Int convertedCell = gridManager.WorldToCell(worldCenter);
        bool conversionSuccess = (convertedCell == testCell);
        Debug.Log($"2. WorldToCell untuk posisi {worldCenter} -> {convertedCell} | Sukses: {conversionSuccess}");

        // Test 3: Cek Ground Tile pada testCell
        bool hasGround = gridManager.HasGroundTile(testCell);
        Debug.Log($"3. HasGroundTile pada cell {testCell} -> {hasGround}");

        // Test 4: Cek Wall Tile pada testCell
        bool hasWall = gridManager.HasWallTile(testCell);
        Debug.Log($"4. HasWallTile pada cell {testCell} -> {hasWall}");

        // Test 5: Cek cell kosong di luar map (misal: 999, 999, 0)
        Vector3Int outsideCell = new Vector3Int(999, 999, 0);
        bool outsideHasGround = gridManager.HasGroundTile(outsideCell);
        bool outsideIsInside = gridManager.IsInsideMap(outsideCell);
        Debug.Log($"5. Cell Kosong {outsideCell} -> HasGround: {outsideHasGround} (Harus False), IsInsideMap: {outsideIsInside} (Harus False)");

        Debug.Log("==== [END GRID FOUNDATION TEST] ====");
    }
}