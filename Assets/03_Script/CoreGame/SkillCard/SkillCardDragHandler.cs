// using UnityEngine;
// using UnityEngine.EventSystems;

// [RequireComponent(typeof(SkillCardView), typeof(CanvasGroup))]
// public class SkillCardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
// {
//     private SkillCardView cardView;
//     private CanvasGroup canvasGroup;
//     private RectTransform rectTransform;
//     private Transform originalParent;
//     private int originalSiblingIndex;
//     private Canvas rootCanvas;

//     private GridManager gridManager;
//     private SkillTargetValidator validator;
//     private SkillRangeVisualizer visualizer;
//     private SkillExecutor executor;
//     private PlayerMovement playerMovement;

//     private void Awake()
//     {
//         cardView = GetComponent<SkillCardView>();
//         canvasGroup = GetComponent<CanvasGroup>();
//         rectTransform = GetComponent<RectTransform>();
//         rootCanvas = GetComponentInParent<Canvas>();

//         FindDependencies();
//     }

//     private void FindDependencies()
//     {
//         if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
//         if (validator == null) validator = FindFirstObjectByType<SkillTargetValidator>();
//         if (visualizer == null) visualizer = FindFirstObjectByType<SkillRangeVisualizer>();
//         if (executor == null) executor = FindFirstObjectByType<SkillExecutor>();
//         if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
//     }

//     public void OnBeginDrag(PointerEventData eventData)
//     {
//         FindDependencies();

//         originalParent = transform.parent;
//         originalSiblingIndex = transform.GetSiblingIndex();

//         // Angkat ke canvas utama agar kartu berada di lapisan paling depan
//         if (rootCanvas != null)
//         {
//             transform.SetParent(rootCanvas.transform, true);
//         }

//         canvasGroup.blocksRaycasts = false;
//         canvasGroup.alpha = 0.7f;

//         // KUNCI: Matikan hover PlayerMovement sementara agar tidak berebut warna tile
//         if (playerMovement != null)
//         {
//             playerMovement.SetPreviewActive(false);
//         }
//     }

//     public void OnDrag(PointerEventData eventData)
//     {
//         rectTransform.position = eventData.position;

//         if (gridManager == null || playerMovement == null || visualizer == null || validator == null) return;

//         Vector3 worldPos = playerMovement.GetMouseWorldPosition();
//         GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(worldPos);

//         bool isValid = validator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, hoveredCoord, out _);
//         visualizer.ShowTargetHighlight(hoveredCoord, isValid);
//     }

//     public void OnEndDrag(PointerEventData eventData)
//     {
//         canvasGroup.blocksRaycasts = true;
//         canvasGroup.alpha = 1f;

//         // Kembalikan kartu ke posisi container semula
//         transform.SetParent(originalParent);
//         transform.SetSiblingIndex(originalSiblingIndex);

//         if (visualizer != null)
//         {
//             visualizer.ClearHighlight();
//         }

//         // KUNCI: Aktifkan kembali hover PlayerMovement
//         if (playerMovement != null)
//         {
//             playerMovement.SetPreviewActive(true);
//         }

//         if (gridManager != null && executor != null && playerMovement != null && cardView != null)
//         {
//             Vector3 worldPos = playerMovement.GetMouseWorldPosition();
//             GridCoordinate targetCoord = gridManager.GetGridCoordinate(worldPos);

//             executor.TryExecuteSmallSword(cardView.CurrentData, targetCoord);
//         }
//     }

//     private void OnDisable()
//     {
//         // Safety: pastikan highlight tidak tertinggal jika drag terinterupsi.
//         if (visualizer != null)
//         {
//             visualizer.ClearHighlight();
//         }

//         if (canvasGroup != null)
//         {
//             canvasGroup.blocksRaycasts = true;
//             canvasGroup.alpha = 1f;
//         }
//     }
// }