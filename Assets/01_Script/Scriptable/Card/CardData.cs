using UnityEngine;

public abstract class CardData : ScriptableObject
{
    [SerializeField] private Sprite _icon;
    [SerializeField] private string _cardName;
    [SerializeField, TextArea] private string _description;

    public Sprite Icon => _icon;
    public string CardName => _cardName;
    public string Description => _description;
    public virtual bool NeedsTarget => false;

    /// <summary>
    /// Runs the card skill.
    /// </summary>
    public abstract void Use(ShotTable table, EntityPlayer player, int glassIndex);
}