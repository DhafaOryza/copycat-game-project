using TMPro;
using UnityEngine;

public class StatusUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _currentText;
    [SerializeField] private TMP_Text _maxText;

    /// <summary>
    /// Shows how much has been drunk and the limit.
    /// </summary>
    public void Refresh(int current, int max)
    {
        _currentText.text = current.ToString();
        _maxText.text = max.ToString();
    }
}