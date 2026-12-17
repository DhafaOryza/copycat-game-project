using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GlassUI : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _strengthText;

    /// <summary>
    /// Sets what happens when this glass is clicked.
    /// </summary>
    public void Initialize(int glassIndex, Action<int> onSelected)
    {
        _button.onClick.AddListener(() => onSelected(glassIndex));
    }

    /// <summary>
    /// Shows the strength and blocks clicking during the preview.
    /// </summary>
    public void ShowStrength(int strength)
    {
        _strengthText.text = strength.ToString();
        SetInteractable(false);
    }

    /// <summary>
    /// Hides the strength and allows the player to pick.
    /// </summary>
    public void HideStrength()
    {
        _strengthText.text = "?";
        SetInteractable(true);
    }

    /// <summary>
    /// Shows the strength of a peeked glass.
    /// </summary>
    public void Reveal(int strength) => _strengthText.text = strength.ToString();

    /// <summary>
    /// Enables or disables clicking.
    /// </summary>
    public void SetInteractable(bool isInteractable)
    {
        _button.interactable = isInteractable;
    }
}