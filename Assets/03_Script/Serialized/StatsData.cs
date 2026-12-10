using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SkillStatEntry
{
    public string statName;
    public float statValue;
    public string displaySuffix;

    public SkillStatEntry(string name, float value, string suffix = "")
    {
        statName = name;
        statValue = value;
        displaySuffix = suffix;
    }

    public override string ToString()
    {
        return $"{statName}: {statValue}{displaySuffix}";
    }
}

[CreateAssetMenu(fileName = "StatsData", menuName = "Game/Skill/Stats Data")]
public class StatsData : ScriptableObject
{
    [SerializeField] private List<SkillStatEntry> stats = new List<SkillStatEntry>();

    public IReadOnlyList<SkillStatEntry> Stats => stats;

    private void OnValidate()
    {
        if (stats == null || stats.Count < 1)
            Debug.LogWarning($"{name}: StatsData harus memiliki minimal 1 statistik!", this);
        else if (stats.Count > 4)
            Debug.LogWarning($"{name}: StatsData memiliki {stats.Count} statistik (maksimal adalah 4)! Hanya 4 pertama yang disarankan.", this);
    }

    public float GetStatValue(string statName, float defaultValue = 0f)
    {
        if (stats == null) return defaultValue;

        for (int i = 0; i < stats.Count; i++)
            if (string.Equals(stats[i].statName, statName, StringComparison.OrdinalIgnoreCase))
                return stats[i].statValue;

        return defaultValue;
    }
}