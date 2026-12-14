using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OxygenUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image _oxygenFillImage;
    [SerializeField] private TextMeshProUGUI _oxygenText;

    [Header("Colors")]
    [SerializeField] private Color _safeColor = Color.cyan;
    [SerializeField] private Color _warningColor = Color.yellow;
    [SerializeField] private Color _dangerColor = Color.red;

    private OxygenSource _oxygenSource;

    public void Initialize()
    {
        if (_oxygenSource == null)
        {
            _oxygenSource = FindFirstObjectByType<OxygenSource>();
        }
    }

    private void Update()
    {
        if (_oxygenSource == null || _oxygenFillImage == null) return;

        float oxygenPercent = _oxygenSource.CurrentOxygen / _oxygenSource.MaxOxygen;
        
        _oxygenFillImage.fillAmount = oxygenPercent;

        if (_oxygenText != null)
        {
            _oxygenText.text = $"{oxygenPercent * 100:F0}%";
        }

        if (!_oxygenSource.IsTethered || _oxygenSource.CurrentOxygen <= 0f)
        {
            _oxygenFillImage.color = _dangerColor;
        }
        else if (oxygenPercent < 0.3f)
        {
            _oxygenFillImage.color = _warningColor;
        }
        else
        {
            _oxygenFillImage.color = _safeColor;
        }
    }
}