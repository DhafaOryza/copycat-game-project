using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Data Source")]
    [SerializeField] private BaseEntity targetEntity;

    [Header("UI Reference")]
    [SerializeField] private Image healthFillImage;

    private void Awake()
    {
        if (targetEntity == null)
        {
            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            if (player != null)
            {
                targetEntity = player.GetComponent<BaseEntity>();
            }
        }
    }

    private void OnEnable()
    {
        if (targetEntity != null)
        {
            targetEntity.OnHealthChanged += HandleHealthChanged;
            RefreshUI();
        }
    }

    private void OnDisable()
    {
        if (targetEntity != null)
        {
            targetEntity.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void Start()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (targetEntity != null)
        {
            HandleHealthChanged(targetEntity.CurrentHealth, targetEntity.MaxHealth);
        }
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (healthFillImage == null) return;

        if (maxHealth <= 0f)
        {
            healthFillImage.fillAmount = 0f;
            return;
        }

        healthFillImage.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
    }
}