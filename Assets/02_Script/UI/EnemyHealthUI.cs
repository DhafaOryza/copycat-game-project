using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.4f, 0f);

    private BaseEntity entity;
    private Transform followTransform;

    private void Awake()
    {
        entity = GetComponentInParent<BaseEntity>();
        if (slider == null) slider = GetComponentInChildren<Slider>();
    }

    private void Start()
    {
        if (entity != null)
        {
            followTransform = entity.transform;
            entity.OnHealthChanged += OnHealthChanged;
            entity.OnDeath += OnDeath;

            slider.value = 1f;
        }
    }

    private void LateUpdate()
    {
        if (followTransform != null)
        {
            transform.position = followTransform.position + offset;
        }
    }

    private void OnHealthChanged(float current, float max)
    {
        if (slider != null)
        {
            slider.value = Mathf.Clamp01(current / max);
        }
    }

    private void OnDeath()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (entity != null)
        {
            entity.OnHealthChanged -= OnHealthChanged;
            entity.OnDeath -= OnDeath;
        }
    }
}