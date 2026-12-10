using TMPro;
using UnityEngine;

public class SkillStatEntryView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statText;

    public void SetData(SkillStatEntry entry)
    {
        if (statText != null)
            statText.text = $"{entry.statName}: {entry.statValue}{entry.displaySuffix}";
    }
}