using UnityEngine;
using LandSword.CoreGame.Player;
using LandSword.CoreGame.Entity;

namespace LandSword.CoreGame.Enemy
{
    /// <summary>
    /// Handles the enemy's specific death logic and provides a reference to the player target.
    /// </summary>
    public class EnemyEntity : EntityBase
    {
        /// <summary>
        /// Gets the transform of the player target.
        /// </summary>
        public Transform TargetTransform { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            
            // Efficiently find the player once during initialization.
            PlayerEntity player = FindFirstObjectByType<PlayerEntity>();
            if (player != null)
            {
                TargetTransform = player.transform;
            }
        }

        /// <summary>
        /// Handles the enemy's death sequence.
        /// </summary>
        protected override void Die()
        {
            Debug.Log($"{gameObject.name} Died.");
            // Add death VFX or loot drop logic here.
            Destroy(gameObject);
        }
    }
}