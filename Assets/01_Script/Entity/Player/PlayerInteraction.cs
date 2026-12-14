using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private LayerMask _generatorLayer;
    [SerializeField] private float _interactionRadius = 0.5f;

    private EntityPlayer _player;
    private EntityGenerator _activeGenerator;
    private bool _isRepairing;
    private float _currentRepairProgress;

    public bool IsRepairing => _isRepairing;
    public float CurrentRepairProgress => _currentRepairProgress;

    private void Awake()
    {
        _player = GetComponent<EntityPlayer>();
    }

    private void Update()
    {
        if (_player == null || _player.IsDead) return;

        HandleInteraction();
    }

    /// <summary>
    /// Handles 'E' key hold to repair nearby generators using LayerMask.
    /// </summary>
    private void HandleInteraction()
    {
        _isRepairing = false;
        _currentRepairProgress = 0f;

        // Detect generator in adjacent grid cell or overlapping
        Collider2D hit = Physics2D.OverlapCircle(transform.position, _interactionRadius, _generatorLayer);
        
        if (hit != null && hit.TryGetComponent(out EntityGenerator generator))
        {
            if (!generator.IsRepaired)
            {
                if (Keyboard.current != null && Keyboard.current.eKey.isPressed)
                {
                    // Player cannot repair while moving
                    if (_player.IsMoving) return;

                    _isRepairing = true;
                    generator.Repair(Time.deltaTime);
                    _currentRepairProgress = generator.RepairProgress;
                }
            }
        }
    }
}