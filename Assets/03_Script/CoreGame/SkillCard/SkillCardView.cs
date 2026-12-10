using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillCardView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI manaCostText;
    [SerializeField] private Image skillImage;
    [SerializeField] private Transform statsContainer;

    [Header("Prefabs & Fallback")]
    [SerializeField] private SkillStatEntryView statEntryPrefab;
    [SerializeField] private Sprite placeholderSprite;

    private readonly List<SkillStatEntryView> spawnedEntries = new List<SkillStatEntryView>();

    public SkillCardDataSO CurrentData { get; private set; }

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
        for (int i = 0 ; i < spawnedEntries.Count ; i++)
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
}