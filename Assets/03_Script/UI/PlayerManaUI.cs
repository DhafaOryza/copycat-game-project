using UnityEngine;
using UnityEngine.UI;

public class PlayerManaUI : MonoBehaviour
{
    [Header("Data Source")]
    [SerializeField] private PlayerBaseEntity playerEntity;

    [Header("UI Reference")]
    [SerializeField] private Image manaFillImage;

    private void Awake()
    {
        if (playerEntity == null)
        {
            playerEntity = FindFirstObjectByType<PlayerBaseEntity>();
        }
    }

    private void OnEnable()
    {
        if (playerEntity != null)
        {
            playerEntity.OnManaChanged += HandleManaChanged;
            RefreshUI();
        }
    }

    private void OnDisable()
    {
        if (playerEntity != null)
        {
            playerEntity.OnManaChanged -= HandleManaChanged;
        }
    }

    private void Start()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (playerEntity != null)
        {
            HandleManaChanged(playerEntity.CurrentMana, playerEntity.MaxMana);
        }
    }

    private void HandleManaChanged(int currentMana, int maxMana)
    {
        if (manaFillImage == null) return;

        if (maxMana <= 0)
        {
            manaFillImage.fillAmount = 0f;
            return;
        }

        manaFillImage.fillAmount = Mathf.Clamp01((float)currentMana / maxMana);
    }
}