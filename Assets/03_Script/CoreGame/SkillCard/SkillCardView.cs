using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillCardView : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI manaCostText;
    [SerializeField] private Image skillImage;
    [SerializeField] private Transform statsContainer;

    [Header("Prefabs & Fallback")]
    [SerializeField] private SkillStatEntryView statEntryPrefab;
    [SerializeField] private Sprite placeholderSprite;

    [Header("Selection Visual")]
    [SerializeField] private float selectedScale = 1.15f;

    private readonly List<SkillStatEntryView> spawnedEntries = new List<SkillStatEntryView>();
    private Vector3 originalScale = Vector3.one;
    private bool isSelected = false;

    public SkillCardDataSO CurrentData { get; private set; }
    public bool IsSelected => isSelected;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void Setup(SkillCardDataSO data)
    {
        CurrentData = data;

        if (manaCostText != null)
            manaCostText.text = $"{data.ManaCost}x";

        if (skillImage != null)
        {
            skillImage.sprite = data.SkillIcon != null ? data.SkillIcon : placeholderSprite;
            skillImage.enabled = skillImage.sprite != null;
        }

        BuildStats(data.StatsData);
    }

    private void BuildStats(StatsData statsData)
    {
        for (int i = 0; i < spawnedEntries.Count; i++)
            if (spawnedEntries[i] != null)
                Destroy(spawnedEntries[i].gameObject);

        spawnedEntries.Clear();

        if (statsData == null || statsData.Stats == null || statEntryPrefab == null || statsContainer == null) return;
        int count = Mathf.Clamp(statsData.Stats.Count, 1, 4);

        for (int i = 0; i < count; i++)
        {
            SkillStatEntryView entryInstance = Instantiate(statEntryPrefab, statsContainer);
            entryInstance.SetData(statsData.Stats[i]);
            spawnedEntries.Add(entryInstance);
        }
    }

    /// <summary>
    /// Mengatur status terpilih kartu dan efek visual pop-up.
    /// </summary>
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        transform.localScale = selected ? originalScale * selectedScale : originalScale;
    }

    /// <summary>
    /// Menangani klik mouse pada kartu di UI.
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        GridPreviewController previewController = FindFirstObjectByType<GridPreviewController>();
        if (previewController != null && CurrentData != null)
        {
            previewController.SelectSkillCard(CurrentData, this);
        }
    }
}