
using UnityEngine;

public class PlayerHealthTester : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private BaseEntity player;

    [Header("Test Settings")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private KeyCode damageKey = KeyCode.H;

    private void Update()
    {
        if (Input.GetKeyDown(damageKey))
        {
            ReducePlayerHealth();
        }
    }

    public void ReducePlayerHealth()
    {
        if (player == null)
        {
            Debug.LogWarning("Player reference is missing!", this);
            return;
        }

        player.TakeDamage(damageAmount);
    }
}
