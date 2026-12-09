using UnityEngine;
using UnityEngine.InputSystem;

namespace LandSword.CoreGame.Player.Weapon
{
    /// <summary>
    /// Base class for all player weapons, providing common properties like fire rate and fire point.
    /// </summary>
    public abstract class PlayerShoot : MonoBehaviour
    {
        [SerializeField] protected Transform _firePoint;
        [SerializeField] protected float _fireRate = 0.1f;
        
        protected float _nextFireTime;

        /// <summary>
        /// Executes the specific firing logic for the weapon. Must be implemented by child classes.
        /// </summary>
        /// <param name="shootAction">The input action for shooting.</param>
        public abstract void Fire(InputAction shootAction);
    }
}