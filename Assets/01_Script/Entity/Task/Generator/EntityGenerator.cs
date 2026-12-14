using UnityEngine;

public class EntityGenerator : EntityBase
{
    [Header("Repair Settings")]
    [SerializeField] private float _repairDuration = 3f;

    [Header("Visual Settings")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _brokenColor = Color.red;
    [SerializeField] private Color _repairedColor = Color.green;

    private float _currentRepairTime;
    private bool _isRepaired;

    public bool IsRepaired => _isRepaired;
    public float RepairProgress => _isRepaired ? 1f : _currentRepairTime / _repairDuration;

    private void Start()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.RegisterGenerator();
        }

        UpdateVisuals();
    }

    private void Update()
    {
        // Slowly drain progress if player stops repairing
        if (!_isRepaired && _currentRepairTime > 0f)
        {
            _currentRepairTime -= Time.deltaTime * 0.5f; // Regress speed
            _currentRepairTime = Mathf.Max(0f, _currentRepairTime);
        }
    }

    /// <summary>
    /// Called by the player to add repair progress.
    /// </summary>
    public void Repair(float deltaTime)
    {
        if (_isRepaired) return;

        _currentRepairTime += deltaTime;
        if (_currentRepairTime >= _repairDuration)
        {
            CompleteRepair();
        }
    }

    private void CompleteRepair()
    {
        _isRepaired = true;
        _currentRepairTime = _repairDuration;
        UpdateVisuals();

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.ReportGeneratorRepaired();
        }
    }

    private void UpdateVisuals()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _isRepaired ? _repairedColor : _brokenColor;
        }
    }
}