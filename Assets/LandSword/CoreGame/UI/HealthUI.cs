using UnityEngine;
using UnityEngine.UI;
using LandSword.CoreGame.Entity;

namespace LandSword.CoreGame.UI
{
    /// <summary>
    /// Updates the UI fill image based on the entity's health changes.
    /// </summary>
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        [SerializeField] private EntityBase _targetEntity;

        /// <summary>
        /// Subscribes to the target entity's health change event.
        /// </summary>
        private void Start()
        {
            if (_targetEntity != null)
            {
                _targetEntity.OnHealthChanged += UpdateHealthBar;
            }
            else
            {
                Debug.LogWarning("Target Entity is not assigned in HealthUI.", this);
            }
        }

        /// <summary>
        /// Unsubscribes from the event when the UI is destroyed to prevent memory leaks.
        /// </summary>
        private void OnDestroy()
        {
            if (_targetEntity != null)
            {
                _targetEntity.OnHealthChanged -= UpdateHealthBar;
            }
        }

        /// <summary>
        /// Calculates the fill amount ratio and updates the UI image.
        /// </summary>
        /// <param name="currentHealth">The current health value.</param>
        /// <param name="maxHealth">The maximum health value.</param>
        private void UpdateHealthBar(float currentHealth, float maxHealth)
        {
            if (_fillImage == null) return;
            
            // Menghitung persentase darah (0.0 sampai 1.0)
            _fillImage.fillAmount = currentHealth / maxHealth;
        }
    }
}