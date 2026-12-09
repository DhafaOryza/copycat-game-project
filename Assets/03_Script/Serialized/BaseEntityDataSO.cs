using UnityEngine;

[CreateAssetMenu(fileName = "BaseEntityDataSO", menuName = "BaseEntityDataSO", order = 0)]
public class BaseEntityDataSO : ScriptableObject 
{
    public string _idEntity;
    public string _nameEntity;
    public float _health;
}
   
