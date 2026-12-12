using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mengelola fase global ON/OFF untuk seluruh trap di level dan mendeteksi penalti trap.
/// </summary>
public class TrapManager : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("Status awal fase trap saat level dimulai atau di-reset (false = OFF, true = ON).")]
    [SerializeField] private bool initialTrapState = false;

    [Header("Tracked Traps")]
    [SerializeField] private List<TrapObject> traps = new List<TrapObject>();

    private bool currentGlobalState;
    public bool CurrentGlobalState => currentGlobalState;

    private void Start()
    {
        CollectTraps();
        ResetTraps();
    }

    public void CollectTraps()
    {
        if (traps == null || traps.Count == 0)
        {
            traps = new List<TrapObject>(FindObjectsByType<TrapObject>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        }

        for (int i = 0; i < traps.Count; i++)
        {
            if (traps[i] != null)
            {
                traps[i].InitializeGridPosition();
            }
        }
    }

    public bool IsTrapActiveAt(Vector3Int cell)
    {
        if (!currentGlobalState) return false;

        for (int i = 0; i < traps.Count; i++)
        {
            if (traps[i] != null && traps[i].CellCoordinate == cell)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasTrapAt(Vector3Int cell)
    {
        for (int i = 0; i < traps.Count; i++)
        {
            if (traps[i] != null && traps[i].CellCoordinate == cell)
            {
                return true;
            }
        }

        return false;
    }

    public void AdvancePhase()
    {
        currentGlobalState = !currentGlobalState;
        UpdateVisuals();
    }

    public void ResetTraps()
    {
        currentGlobalState = initialTrapState;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        for (int i = 0; i < traps.Count; i++)
        {
            if (traps[i] != null)
            {
                traps[i].SetState(currentGlobalState);
            }
        }
    }
}