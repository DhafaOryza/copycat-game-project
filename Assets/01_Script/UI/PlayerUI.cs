using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EntityPlayer _player;
    [SerializeField] private Image _oxygenFillImage; // Tarik objek 'Fill' ke sini
    [SerializeField] private TextMeshProUGUI _oxygenText; // Tarik objek 'Text (TMP)' ke sini

    [Header("Colors")]
    [SerializeField] private Color _safeColor = Color.cyan;
    [SerializeField] private Color _warningColor = Color.yellow;
    [SerializeField] private Color _dangerColor = Color.red;

    private void Start()
    {
        // Jika player belum di-assign di Inspector, coba cari otomatis
        if (_player == null)
        {
            _player = FindFirstObjectByType<EntityPlayer>();
        }
    }

    private void Update()
    {
        if (_player == null || _oxygenFillImage == null) return;

        // Hitung persentase oksigen (0.0 sampai 1.0)
        float oxygenPercent = _player.CurrentOxygen / _player.MaxOxygen;
        
        // Update Fill Amount pada Image
        _oxygenFillImage.fillAmount = oxygenPercent;

        // Update Text persentase
        if (_oxygenText != null)
        {
            _oxygenText.text = $"{oxygenPercent * 100:F0}%";
        }

        // Ubah warna bar berdasarkan status
        if (_player.IsDead)
        {
            _oxygenFillImage.color = Color.black;
        }
        else if (!_player.IsTethered)
        {
            // Jika tali putus, warnanya merah
            _oxygenFillImage.color = _dangerColor;
        }
        else if (oxygenPercent < 0.3f)
        {
            // Jika oksigen sekarat (di bawah 30%), kuning
            _oxygenFillImage.color = _warningColor;
        }
        else
        {
            // Normal
            _oxygenFillImage.color = _safeColor;
        }
    }
}