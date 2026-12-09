using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerEntityDataSO",
    menuName = "Game/Entity/Player Entity Data"
)]
public class PlayerEntityDataSO : BaseEntityDataSO
{
    [Header("Player Specific Stats")]
    [Min(0)]
    [SerializeField] private int maxMana = 50;

    public int MaxMana => maxMana;
}