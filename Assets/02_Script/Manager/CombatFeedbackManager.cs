using UnityEngine;

[DisallowMultipleComponent]
public class CombatFeedbackManager : MonoBehaviour
{
    public static CombatFeedbackManager Instance { get; private set; }

    [SerializeField] private MainCameraFollow cameraFollow;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (cameraFollow == null)
        {
            cameraFollow = MainCameraFollow.Instance != null 
                ? MainCameraFollow.Instance 
                : FindAnyObjectByType<MainCameraFollow>();
        }
    }

    /// <summary>
    /// Dipanggil saat Player menyerang Entity. Menggunakan BodyPosition fisik aktual.
    /// </summary>
    public void PlayHitFeedback(BaseEntity targetEntity)
    {
        if (targetEntity != null)
        {
            PlayHitFeedback(targetEntity.BodyPosition);
        }
    }

    public void PlayHitFeedback(Vector3 hitTargetPosition)
    {
        if (cameraFollow != null)
        {
            cameraFollow.PlayHitSequence(hitTargetPosition);
        }
        else if (MainCameraFollow.Instance != null)
        {
            MainCameraFollow.Instance.PlayHitSequence(hitTargetPosition);
        }
    }
}