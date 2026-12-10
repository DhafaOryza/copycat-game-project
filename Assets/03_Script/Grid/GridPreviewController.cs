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

    private GridPreviewMode currentMode = GridPreviewMode.PlayerMovement;
    private GridPreviewMode previousMode = GridPreviewMode.PlayerMovement;
    private BaseEntity selectedEntity;

    private SkillCardDataSO selectedSkillData;
    private SkillCardView selectedSkillCardView;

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
        // 1. KLIK KANAN: Batalkan SkillExecute mode jika sedang aktif
        if (Input.GetMouseButtonDown(1))
        {
            if (currentMode == GridPreviewMode.SkillExecute)
            {
                CancelSkillExecute();
                return;
            }
        }

        // 2. Mode SkillExecute: Kelola hover target merah dan eksekusi klik kiri
        if (currentMode == GridPreviewMode.SkillExecute)
        {
            HandleSkillExecuteInput();
            return;
        }

        // 3. Mode Normal (PlayerMovement / EntityVision): Abaikan jika kursor di atas UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        HandleStandardInput();
    }

    /// <summary>
    /// Dipanggil saat kartu di deck diklik.
    /// </summary>
    public void SelectSkillCard(SkillCardDataSO skillData, SkillCardView cardView)
    {
        // Jika mengklik kartu yang sama yang sedang terpilih -> batalkan
        if (currentMode == GridPreviewMode.SkillExecute && selectedSkillCardView == cardView)
        {
            CancelSkillExecute();
            return;
        }

        // Jika sebelumnya sudah ada kartu lain yang terpilih, normalkan skalanya
        if (selectedSkillCardView != null)
        {
            selectedSkillCardView.SetSelected(false);
        }

        // Simpan mode sebelumnya untuk pemulihan saat cancel
        if (currentMode != GridPreviewMode.SkillExecute)
        {
            previousMode = currentMode;
        }

        selectedSkillData = skillData;
        selectedSkillCardView = cardView;
        selectedSkillCardView.SetSelected(true);

        SetMode(GridPreviewMode.SkillExecute, selectedEntity);
    }

    /// <summary>
    /// Membatalkan mode SkillExecute dan kembali ke mode sebelumnya.
    /// Dapat dihubungkan ke tombol Cancel UI di masa depan.
    /// </summary>
    public void CancelSkillExecute()
    {
        if (currentMode != GridPreviewMode.SkillExecute) return;

        if (selectedSkillCardView != null)
        {
            selectedSkillCardView.SetSelected(false);
            selectedSkillCardView = null;
        }

        selectedSkillData = null;

        if (skillVisualizer != null)
        {
            skillVisualizer.ClearHighlight();
        }

        // Kembalikan ke mode sebelumnya
        SetMode(previousMode, selectedEntity);
    }

    private void HandleSkillExecuteInput()
    {
        Vector3 mouseWorld = playerMovement.GetMouseWorldPosition();
        GridCoordinate hoveredCoord = gridManager.GetGridCoordinate(mouseWorld);

        // Update hover visual (Merah jika di atas Enemy yang valid, Biru jika tidak)
        if (skillVisualizer != null && playerMovement != null)
        {
            skillVisualizer.UpdateHoverTarget(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, skillValidator);
        }

        // KLIK KIRI: Eksekusi skill jika kursor berada di atas target valid
        if (Input.GetMouseButtonDown(0))
        {
            // Abaikan jika pemain mengklik elemen UI (misal mengklik kartu lain di deck)
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            if (!gridManager.IsInsideGrid(hoveredCoord)) return;

            // Validasi target
            if (skillValidator != null && skillValidator.ValidateSmallSwordTarget(playerMovement.CurrentCoordinate, hoveredCoord, selectedSkillData, out _))
            {
                bool success = skillExecutor.TryExecuteSmallSword(selectedSkillData, hoveredCoord);
                if (success)
                {
                    // Sukses: bersihkan seleksi dan kembalikan ke PlayerMovement
                    if (selectedSkillCardView != null)
                    {
                        selectedSkillCardView.SetSelected(false);
                        selectedSkillCardView = null;
                    }

                    selectedSkillData = null;
                    skillVisualizer.ClearHighlight();
                    SetMode(GridPreviewMode.PlayerMovement, playerMovement.GetComponent<BaseEntity>());
                }
            }
            else
            {
                Debug.Log("<color=yellow>[Skill]</color> Target tidak valid untuk dieksekusi.");
            }
        }
    }

    private void HandleStandardInput()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 mouseWorld = playerMovement.GetMouseWorldPosition();
        GridCoordinate clickedCoord = gridManager.GetGridCoordinate(mouseWorld);

        if (!gridManager.IsInsideGrid(clickedCoord)) return;

        BaseEntity clickedEntity = occupancyManager.GetEntityAt(clickedCoord);

        // Klik Enemy -> Tampilkan Vision Enemy
        if (clickedEntity is EnemyBaseEntity enemy && !enemy.IsDead)
        {
            SetMode(GridPreviewMode.EntityVision, enemy);
            return;
        }

        // Klik Player -> Kembali ke PlayerMovement atau jalankan Wait
        if (clickedEntity is PlayerBaseEntity player)
        {
            if (currentMode == GridPreviewMode.EntityVision)
                SetMode(GridPreviewMode.PlayerMovement, player);
            else if (currentMode == GridPreviewMode.PlayerMovement)
                playerMovement.ExecuteWait();

            return;
        }

        // Klik petak kosong -> Pergerakan
        if (currentMode == GridPreviewMode.PlayerMovement && clickedEntity == null)
        {
            playerMovement.TryMoveTo(clickedCoord);
        }
    }

    public void SetMode(GridPreviewMode newMode, BaseEntity targetEntity)
    {
        // Bersihkan seluruh preview sebelum berganti mode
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
                if (skillVisualizer != null && playerMovement != null && selectedSkillData != null)
                {
                    skillVisualizer.ShowSkillRange(playerMovement.CurrentCoordinate, selectedSkillData);
                }
                break;
        }
    }
}