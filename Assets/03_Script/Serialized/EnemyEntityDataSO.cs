using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyEntityDataSO",
    menuName = "Game/Entity/Enemy Entity Data"
)]
public class EnemyEntityDataSO : BaseEntityDataSO
{
    [Header("Vision Configuration")]
    [Min(1)]
    [SerializeField] private int visionRange = 1;

    [Header("Combat Configuration")]
    [Min(1f)]
    [SerializeField] private float attackDamage = 15f;

    public int VisionRange => visionRange;
    public float AttackDamage => attackDamage;
}