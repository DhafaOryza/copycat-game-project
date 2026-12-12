using TMPro;
using UnityEngine;

/// <summary>
/// Bertanggung jawab menampilkan sisa langkah ke layar menggunakan TextMeshPro.
/// Terpisah sepenuhnya dari logika inti MoveCounter.
/// </summary>
public class MoveCounterUI : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private MoveCounter moveCounter;
    [SerializeField] private TextMeshProUGUI movesText;

    [Header("Display Format")]
    [SerializeField] private string prefix = "MOVES: ";


    private void Start()
    {
        if (moveCounter == null) 
            moveCounter = FindAnyObjectByType<MoveCounter>();
        if (movesText == null)
            movesText =  GetComponent<TextMeshProUGUI>();
        if (moveCounter != null) 
            UpdateText(moveCounter.RemainingMoves);
    }

    private void OnEnable()
    {
        if (moveCounter != null) 
            moveCounter.OnMoveCountChanged += UpdateText;
    }
    private void OnDisable()
    {
        if (moveCounter != null)
            moveCounter.OnMoveCountChanged -= UpdateText;
    }

    private void UpdateText(int remainingMoves)
    {
        if (movesText != null) movesText.text = $"{prefix}{remainingMoves}";
    }
}