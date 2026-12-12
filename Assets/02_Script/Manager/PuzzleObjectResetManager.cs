using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bertanggung jawab mencatat seluruh PuzzleObject di scene dan mengatur
/// proses reset kondisi awal serta rebuild occupancy saat pemain kehabisan langkah.
/// Bukan Singleton; diakses melalui GameManager.Instance.ResetManager.
/// </summary>
public class PuzzleObjectResetManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PuzzleOccupancyManager occupancyManager;

    [Header("Tracked Objects")]
    [Tooltip("Daftar objek puzzle yang dipantau. Jika kosong, akan otomatis dicari saat Start.")]
    [SerializeField] private List<PuzzleObject> trackedObjects = new List<PuzzleObject>();

    private void Start()
    {
        EnsureDependencies();
        CollectPuzzleObjects();
    }

    private void EnsureDependencies()
    {
        if (occupancyManager == null && GameManager.Instance != null)
        {
            occupancyManager = GameManager.Instance.OccupancyManager;
        }
    }

    /// <summary>
    /// Mengumpulkan seluruh PuzzleObject di scene (termasuk yang nonaktif) saat level dimulai.
    /// </summary>
    public void CollectPuzzleObjects()
    {
        if (trackedObjects == null || trackedObjects.Count == 0)
        {
            trackedObjects = new List<PuzzleObject>(FindObjectsByType<PuzzleObject>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        }
    }

    /// <summary>
    /// Mengembalikan seluruh PuzzleObject ke posisi dan status awalnya,
    /// lalu membangun ulang catatan occupancy secara bersih.
    /// </summary>
    public void ResetAllObjects()
    {
        EnsureDependencies();

        // 1. Kosongkan seluruh occupancy lama
        if (occupancyManager != null)
        {
            occupancyManager.Clear();
        }

        // 2. Pulihkan setiap objek puzzle ke posisi awal dan daftarkan kembali
        foreach (var obj in trackedObjects)
        {
            if (obj == null) continue;

            obj.ResetToInitialState();

            // Daftarkan ulang ke occupancy hanya jika objek dalam keadaan aktif
            if (obj.gameObject.activeSelf && occupancyManager != null)
            {
                occupancyManager.Register(obj, obj.CurrentCell);
            }
        }
    }
}