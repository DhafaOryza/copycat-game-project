using System;
using UnityEngine;

[Serializable]
public class EnemyPose
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private float _width;
    [SerializeField] private float _height;

    public Sprite Sprite => _sprite;
    public float Width => _width;
    public float Height => _height;
}