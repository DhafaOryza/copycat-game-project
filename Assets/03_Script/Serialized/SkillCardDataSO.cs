using UnityEngine;

public enum SkillType
{
    MeleeAttack,
    RangedAttack,
    Movement,
    Utility
}

[CreateAssetMenu(fileName = "SkillCardDataSO", menuName = "Game/Skill/Skill Card Data")]
public class SkillCardDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string skillId;
    [SerializeField] private string skillName;
    [SerializeField] private Sprite skillIcon;
    [SerializeField] private SkillType skillType = SkillType.MeleeAttack;

    [Header("Cost & Turn Trigger")]
    [Min(0)]
    [SerializeField] private int manaCost = 3;
    [Tooltip("Jika true, penggunaan skill ini akan memicu Enemy Turn.")]
    [SerializeField] private bool triggerTurn = false;

    [Header("Stats Data Reference")]
    [SerializeField] private StatsData statsData;

    public string SkillId => skillId;
    public string SkillName => skillName;
    public Sprite SkillIcon => skillIcon;
    public SkillType SkillType => skillType;
    public int ManaCost => manaCost;
    public bool TriggerTurn => triggerTurn;
    public StatsData StatsData => statsData;
}