using UnityEngine;
using UnityEngine.EventSystems;

public enum GridPreviewMode
{
    PlayerMovement,
    EntityVision
}

public class GridPreviewController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private EntityVisionPreview visionPreview;

    private GridPreviewMode currentMode = GridPreviewMode.PlayerMovement;
    private BaseEntity selectedEntity;

    public GridPreviewMode CurrentMode => currentMode;

    private void Start()
    {
        if (playerMovement != null)
        {
            selectedEntity = playerMovement.GetComponent<BaseEntity>();
            SetMode(GridPreviewMode.PlayerMovement, selectedEntity);
        }
    }

    private void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        HandleInput();
    }

    private void HandleInput()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 mouseWorld = playerMovement.GetMouseWorldPosition();
        GridCoordinate clickedCoord = gridManager.GetGridCoordinate(mouseWorld);

        if (!gridManager.IsInsideGrid(clickedCoord)) return;

        BaseEntity clickedEntity = occupancyManager.GetEntityAt(clickedCoord);

        if (clickedEntity is EnemyBaseEntity enemy && !enemy.IsDead)
        {
            SetMode(GridPreviewMode.EntityVision, enemy);
            return;
        }

        if (clickedEntity is PlayerBaseEntity player)
        {
            if (currentMode == GridPreviewMode.EntityVision)
                SetMode(GridPreviewMode.PlayerMovement, player);
            else if (currentMode == GridPreviewMode.PlayerMovement)
                playerMovement.ExecuteWait();

            return;
        }

        if (currentMode == GridPreviewMode.PlayerMovement && clickedEntity == null)
            playerMovement.TryMoveTo(clickedCoord);
    }

    public void SetMode(GridPreviewMode newMode, BaseEntity targetEntity)
    {
        visionPreview.ClearPreview();
        playerMovement.SetPreviewActive(false);

        currentMode = newMode;
        selectedEntity = targetEntity;

        switch (currentMode)
        {
            case GridPreviewMode.PlayerMovement:
                playerMovement.SetPreviewActive(true);
                break;

            case GridPreviewMode.EntityVision:
                if (selectedEntity is EnemyBaseEntity enemy && !enemy.IsDead)
                {
                    EnemyAIController ai = enemy.GetComponent<EnemyAIController>();
                    if (ai != null && enemy.EnemyData != null)
                    {
                        visionPreview.ShowVision(ai.CurrentCoordinate, enemy.EnemyData.VisionRange);
                    }
                }
            break;
        }
    }
}