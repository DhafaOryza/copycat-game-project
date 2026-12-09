using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using LandSword.CoreGame.Player.Weapon;
using LandSword.CoreGame.Entity;

namespace LandSword.CoreGame.Player
{
    /// <summary>
    /// Handles the player's specific death logic and triggers scene reload.
    /// </summary>
    public class PlayerEntity : EntityBase
    {
        [SerializeField] private float _restartDelay = 1.5f;

        private PlayerMovement _movement;
        private PlayerAim _aim;
        private PlayerWeaponController _weaponController;

        /// <summary>
        /// Caches the player's control scripts to disable them upon death.
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            
            _movement = GetComponent<PlayerMovement>();
            _aim = GetComponent<PlayerAim>();
            _weaponController = GetComponent<PlayerWeaponController>();
        }

        /// <summary>
        /// Disables player controls and starts the scene reload sequence.
        /// </summary>
        protected override void Die()
        {
            Debug.Log("Player Died! Game Over.");

            // Disable controls so the player cannot move or shoot while waiting
            if (_movement != null) _movement.enabled = false;
            if (_aim != null) _aim.enabled = false;
            if (_weaponController != null) _weaponController.enabled = false;

            // Optional: Disable visual (Sprite Renderer) or Collider if needed
            // GetComponent<Collider2D>().enabled = false;
            // GetComponent<SpriteRenderer>().enabled = false;

            StartCoroutine(ReloadSceneRoutine());
        }

        /// <summary>
        /// Waits for a specified delay before reloading the active scene.
        /// </summary>
        private IEnumerator ReloadSceneRoutine()
        {
            yield return new WaitForSeconds(_restartDelay);
            
            // Reload the current active scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}