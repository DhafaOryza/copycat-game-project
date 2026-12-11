using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum GridPreviewMode
{
    PlayerMovement,
    EntityVision,
    SkillExecute
}

public class GridPreviewController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private OccupancyManager occupancyManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private EntityVisionPreview visionPreview;
    [SerializeField] private SkillRangeVisualizer skillVisualizer;
    [SerializeField] private SkillTargetValidator skillValidator;
    [SerializeField] private SkillExecutor skillExecutor;
    [SerializeField] private DodgePathCalculator dodgeCalculator;

    private GridPreviewMode currentMode = GridPreviewMode.PlayerMovement;
    private GridPreviewMode previousMode = GridPreviewMode.PlayerMovement;
    private BaseEntity selectedEntity;

    private SkillCardDataSO selectedSkillData;
    private SkillCardView selectedSkillCardView;
    private List<GridCoordinate> currentDodgeDestinations = new List<GridCoordinate>();
    private bool isExecutingSkillAction = false;

    public GridPreviewMode CurrentMode => currentMode;

    private void Awake()
    {
        if (gridManager == null) gridManager = FindFirstObjectByType<GridManager>();
        if (occupancyManager == null) occupancyManager = FindFirstObjectByType<OccupancyManager>();
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (visionPreview == null) visionPreview = FindFirstObjectByType<EntityVisionPreview>();
        if (skillVisualizer == null) skillVisualizer = FindFirstObjectByType<SkillRangeVisualizer>();
        if (skillValidator == null) skillValidator = FindFirstObjectByType<SkillTargetValidator>();
        if (skillExecutor == null) skillExecutor = FindFirstObjectByType<SkillExecutor>();
        if (dodgeCalculator == null) dodgeCalculator = FindFirstObjectByType<DodgePathCalculator>();
    }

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
        if (isExecutingSkillAction) return;

        // 1. KLIK KANAN: Batalkan SkillExecute
        if (Input.GetMouseButtonDown(1))
        {
            if (currentMode == GridPreviewMode.SkillExecute)
            {
                CancelSkillExecute();
                return;
            }
        }

        // 2. Mode SkillExecute
        if (currentMode == GridPreviewMode.SkillExecute)
        {
            HandleSkillExecuteInput();
            return;
        }

        // 3. Mode Normal
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        HandleStandardInput();
    }

    public void SelectSkillCard(SkillCardDataSO skillData, SkillCardView cardView)
    {
        if (isExecutingSkillAction) return;

        if (currentMode == GridPreviewMode.SkillExecute && selectedSkillCardView == cardView)
        {
            CancelSkillExecute();
            return;
        }

        if (selectedSkillCardView != null)
        {
            selectedSkillCardView.SetSelected(false);
        }

        if (currentMode != GridPreviewMode.SkillExecute)
        {
            previousMode = currentMode;
        }

        selectedSkillData = skillData;
        selectedSkillCardView = cardView;
        selectedSkillCardView.SetSelected(true);

        SetMode(GridPreviewMode.SkillExecute, selectedEntity);
    }

    public void CancelSkillExecute()
    {
        if (currentMode != GridPreviewMode.SkillExecute || isExecutingSkillAction) return;

        if (selectedSkillCardView != null)
        {
            selectedSkillCardView.SetSelected(false);
            selectedSkillCardView = null;
        }

        selectedSkillData = null;
        currentDodgeDestinations.Clear();

        if (skillVisualizer != null)
        {
            skillVisualizer.ClearHighlight();
        }

        SetMode(previousMode, selectedEntity);
    }

    private void HandleSkillExecuteInput()
    {
        Vector3 mouseWorld = playerMovement.GetMouseWorldPosition();
        GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(mouseWorld);

        // A. DODGE (MOVEMENT)
        if (selectedSkillData.SkillType == SkillType.Movement)
        {
            if (skillVisualizer != null) skillVisualizer.UpdateHoverDodge(hoveredCoord, currentDodgeDestinations);

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (!gridManager.IsInsideGrid(hoveredCoord)) return;

                if (currentDodgeDestinations.Contains(hoveredCoord))
                {
                    bool success = skillExecutor.TryExecuteDodge(selectedSkillData, hoveredCoord, currentDodgeDestinations);
                    if (success) FinishSkillExecution();
                }
            }
        }
        // B. UTILITY (REGEN MANA)
        else if (selectedSkillData.SkillType == SkillType.Utility)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (!gridManager.IsInsideGrid(hoveredCoord)) return;

                if (hoveredCoord == playerMovement.CurrentCoordinate)
                {
                    bool success = skillExecutor.TryExecuteRegenMana(selectedSkillData);
                    if (success) FinishSkillExecution();
                }
            }
        }
        // C. LONGRANGE (8 ARAH & PROJECTILE)
        else if (selectedSkillData.SkillType == SkillType.RangedAttack)
        {
            if (skillVisualizer != null && playerMovement != null)
            {
                skillVisualizer.UpdateHoverLongRange(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, skillValidator);
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (!gridManager.IsInsideGrid(hoveredCoord)) return;

                if (skillValidator != null && skillValidator.ValidateRangedAttackTarget(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, out _))
                {
                    bool started = skillExecutor.TryExecuteLongRange(selectedSkillData, hoveredCoord, () =>
                    {
                        isExecutingSkillAction = false;
                        FinishSkillExecution();
                    });

                    if (started)
                    {
                        isExecutingSkillAction = true;
                        if (skillVisualizer != null) skillVisualizer.ClearHighlight();
                    }
                    else
                    {
                        // Gagal mulai (mis. mana habis / target/dependensi tidak valid): jangan lock mode, fallback.
                        CancelSkillExecute();
                    }
                }
            }
        }
        // D. MELEE ATTACK (SMALL SWORD)
        else
        {
            if (skillVisualizer != null && playerMovement != null)
            {
                skillVisualizer.UpdateHoverTarget(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, skillValidator);
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (!gridManager.IsInsideGrid(hoveredCoord)) return;

                if (skillValidator != null && skillValidator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, out _))
                {
                    bool success = skillExecutor.TryExecuteSmallSword(selectedSkillData, hoveredCoord);
                    if (success) FinishSkillExecution();
                }
            }
        }
    }

    private void FinishSkillExecution()
    {
        if (selectedSkillCardView != null)
        {
            selectedSkillCardView.SetSelected(false);
            selectedSkillCardView = null;
        }

        selectedSkillData = null;
        currentDodgeDestinations.Clear();
        if (skillVisualizer != null) skillVisualizer.ClearHighlight();

        SetMode(GridPreviewMode.PlayerMovement, playerMovement.GetComponent<BaseEntity>());
    }

    private void HandleStandardInput()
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
        {
            playerMovement.TryMoveTo(clickedCoord);
        }
    }

    public void SetMode(GridPreviewMode newMode, BaseEntity targetEntity)
    {
        if (visionPreview != null) visionPreview.ClearPreview();
        if (playerMovement != null) playerMovement.SetPreviewActive(false);
        if (skillVisualizer != null) skillVisualizer.ClearHighlight();

        currentMode = newMode;
        selectedEntity = targetEntity;

        switch (currentMode)
        {
            case GridPreviewMode.PlayerMovement:
                if (playerMovement != null) playerMovement.SetPreviewActive(true);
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

            case GridPreviewMode.SkillExecute:
                if (selectedSkillData != null && playerMovement != null)
                {
                    if (selectedSkillData.SkillType == SkillType.Movement)
                    {
                        int range = 1;
                        if (selectedSkillData.StatsData != null)
                        {
                            float rVal = selectedSkillData.StatsData.GetStatValue("Range", 1f);
                            if (rVal > 0f) range = Mathf.RoundToInt(rVal);
                        }

                        if (dodgeCalculator != null)
                        {
                            currentDodgeDestinations = dodgeCalculator.CalculateDodgeDestinations(playerMovement.CurrentCoordinate, range);
                            skillVisualizer.ShowDodgeDestinations(currentDodgeDestinations);
                        }
                    }
                    else if (selectedSkillData.SkillType == SkillType.Utility)
                    {
                        if (skillVisualizer != null) skillVisualizer.ClearHighlight();
                    }
                    else if (selectedSkillData.SkillType == SkillType.RangedAttack)
                    {
                        skillVisualizer.ShowLongRange(playerMovement.CurrentCoordinate, selectedSkillData);
                    }
                    else
                    {
                        skillVisualizer.ShowSkillRange(playerMovement.CurrentCoordinate, selectedSkillData);
                    }
                }
                break;
        }
    }
}