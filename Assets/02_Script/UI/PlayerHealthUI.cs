using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player Reference (No Tag)")]
    [Tooltip("Tarik objek Player ke sini. Jika kosong, otomatis diambil dari WaveManager.")]
    [SerializeField] private BaseEntity playerEntity;

    [Header("UI Elements")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Text healthText;
    [SerializeField] private float smoothSpeed = 8f;

    private float targetValue = 1f;

    private void Start()
    {
        // Ambil referensi dari WaveManager jika belum diisi manual
        if (playerEntity == null && WaveManager.Instance != null)
        {
            playerEntity = WaveManager.Instance.PlayerEntity;
        }

        if (playerEntity != null)
        {
            playerEntity.OnHealthChanged += UpdateHealthUI;
            UpdateHealthUI(playerEntity.CurrentHealth, playerEntity.MaxHealth);
        }
    }

    private void Update()
    {
        if (healthSlider != null)
        {
            healthSlider.value = Mathf.Lerp(healthSlider.value, targetValue, Time.deltaTime * smoothSpeed);
        }
    }

    private void UpdateHealthUI(float current, float max)
    {
        targetValue = Mathf.Clamp01(current / max);
        if (healthText != null)
        {
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }
    }

    private void OnDestroy()
    {
        if (playerEntity != null)
        {
            playerEntity.OnHealthChanged -= UpdateHealthUI;
        }
    }
}