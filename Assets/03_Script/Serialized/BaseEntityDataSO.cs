using UnityEngine;

[CreateAssetMenu(
    fileName = "BaseEntityDataSO",
    menuName = "Game/Entity/Base Entity Data"
)]
public class BaseEntityDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string entityId;
    [SerializeField] private string entityName;

    [Header("Base Stats")]
    [Min(1)]
    [SerializeField] private float maxHealth = 100f;

    public string EntityId => entityId;
    public string EntityName => entityName;
    public float MaxHealth => maxHealth;
}