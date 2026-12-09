using LandSword.CoreGame.entity;
using UnityEngine;

namespace LandSword.CoreGame.Player
{
    /// <summary>
    /// Handles the player's specific death logic.
    /// </summary>
    public class PlayerEntity : EntityBase
    {
        /// <summary>
        /// Handles the player's death sequence.
        /// </summary>
        protected override void Die()
        {
            Debug.Log("Player Died! Game Over.");
            // Add Game Over UI or Scene reload logic here.
            gameObject.SetActive(false);
        }
    }
}