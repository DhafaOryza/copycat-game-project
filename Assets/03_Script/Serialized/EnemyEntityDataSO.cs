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

    public int VisionRange => visionRange;
}