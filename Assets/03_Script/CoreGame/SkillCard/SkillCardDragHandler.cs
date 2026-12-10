using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SkillCardView), typeof(CanvasGroup))]
public class SkillCardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private SkillCardView cardView;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Transform originalParent;
    private int originalSiblingIndex;

    private GridManager gridManager;
    private SkillTargetValidator validator;
    private SkillRangeVisualizer visualizer;
    private SkillExecutor executor;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        cardView = GetComponent<SkillCardView>();
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        gridManager = FindFirstObjectByType<GridManager>();
        validator = FindFirstObjectByType<SkillTargetValidator>();
        visualizer = FindFirstObjectByType<SkillRangeVisualizer>();
        executor = FindFirstObjectByType<SkillExecutor>();
        playerMovement = FindFirstObjectByType<PlayerMovement>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();

        // Angkat ke canvas teratas agar tidak tertutup kartu lain
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.position = eventData.position;

        if (gridManager == null || playerMovement == null || visualizer == null || validator == null) return;

        Vector3 worldPos = playerMovement.GetMouseWorldPosition();
        GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(worldPos);

        bool isValid = validator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, hoveredCoord, out _);
        visualizer.ShowTargetHighlight(hoveredCoord, isValid);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        transform.SetParent(originalParent);
        transform.SetSiblingIndex(originalSiblingIndex);

        if (visualizer != null)
        {
            visualizer.ClearHighlight();
        }

        if (gridManager != null && executor != null && playerMovement != null && cardView != null)
        {
            Vector3 worldPos = playerMovement.GetMouseWorldPosition();
            GridCoordinate targetCoord = gridManager.GetGridCoordinate(worldPos);

            // Eksekusi skill jika dilepaskan di target valid
            executor.TryExecuteSmallSword(cardView.CurrentData, targetCoord);
        }
    }
}