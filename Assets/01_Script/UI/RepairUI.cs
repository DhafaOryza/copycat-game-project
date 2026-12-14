using UnityEngine;
using UnityEngine.UI;

public class RepairUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image _repairFillImage;
    [SerializeField] private PlayerInteraction _interaction;

    private void Start()
    {
        if (_interaction == null) 
            _interaction = FindFirstObjectByType<PlayerInteraction>();
        
        if (_repairFillImage != null) 
            _repairFillImage.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_interaction == null || _repairFillImage == null) return;

        // Show UI only while player is actively holding 'E'
        if (_interaction.IsRepairing)
        {
            if (!_repairFillImage.gameObject.activeSelf) 
                _repairFillImage.gameObject.SetActive(true);

            _repairFillImage.fillAmount = _interaction.CurrentRepairProgress;
        }
        else
        {
            if (_repairFillImage.gameObject.activeSelf) 
                _repairFillImage.gameObject.SetActive(false);
        }
    }
}