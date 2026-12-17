using UnityEngine;
using UnityEngine.UI;

public class EnemyView : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private Image _enemyImage;
    [SerializeField] private EnemyPose _offeringPose;
    [SerializeField] private EnemyPose _choosingCardPose;
    [SerializeField] private EnemyPose _drinkingPose;
    [SerializeField] private EnemyPose _defeatedPose;

    /// <summary>
    /// Connects round events. Called by PlayerUI.
    /// </summary>
    public void Initialize()
    {
        _roundManager.TurnStarted += ShowOffering;
        _roundManager.SelectionStarted += ShowChoosingCard;
        _roundManager.TurnResolved += ShowDrinking;
        _roundManager.RoundFinished += ShowResult;
    }

    private void OnDestroy()
    {
        _roundManager.TurnStarted -= ShowOffering;
        _roundManager.SelectionStarted -= ShowChoosingCard;
        _roundManager.TurnResolved -= ShowDrinking;
        _roundManager.RoundFinished -= ShowResult;
    }

    private void ShowOffering() => ApplyPose(_offeringPose);

    private void ShowChoosingCard() => ApplyPose(_choosingCardPose);

    private void ShowDrinking() => ApplyPose(_drinkingPose);

    /// <summary>
    /// Shows the defeated pose only when the enemy loses.
    /// </summary>
    private void ShowResult(bool isPlayerWin)
    {
        ApplyPose(isPlayerWin ? _defeatedPose : _offeringPose);
    }

    /// <summary>
    /// Changes the sprite and resizes the image in UI units.
    /// </summary>
    private void ApplyPose(EnemyPose pose)
    {
        if (pose.Sprite == null) return;

        _enemyImage.sprite = pose.Sprite;

        // Zero or less uses the original sprite size on that axis
        float width = pose.Width > 0f ? pose.Width : pose.Sprite.rect.width;
        float height = pose.Height > 0f ? pose.Height : pose.Sprite.rect.height;

        _enemyImage.rectTransform.sizeDelta = new Vector2(width, height);
    }
}