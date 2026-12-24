using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyNoticePanel : MonoBehaviour
{
    [Header("Layout")]
    public RectTransform fit, poster, portraitFrame;
    public CanvasGroup details, controls;
    public Button continueButton, actionButton;

    [Header("Bounty details")]
    public RawImage portrait;
    public TextMeshProUGUI subtitle, outlaw, gang, status, reward;

    [Header("Runtime text")]
    [Tooltip("Use {difficulty} for the bounty difficulty.")]
    public string subtitleText = "{difficulty}   /   WANTED";
    [Tooltip("Shown before the first kill. Use {goal} for the gang size.")]
    public string objectiveText = "Defeat {goal} gang members";
    [Tooltip("Use {kills} for progress and {goal} for the gang size.")]
    public string progressText = "{kills} / {goal}   GANG KILLS";
    public string rewardText = "{coins} COINS";

    private Sequence _intro;

    private void OnEnable() => OnRectTransformDimensionsChange();

    private void OnRectTransformDimensionsChange()
    {
        if (!fit) return;
        var bounds = ((RectTransform)transform).rect;
        fit.localScale = Vector3.one * Mathf.Min(1, bounds.width / fit.sizeDelta.x, bounds.height / fit.sizeDelta.y);
    }

    internal void Show(BountyContract offer, int kills)
    {
        portrait.texture = Resources.Load<Texture2D>("Bounties/Poster" + offer.Target);
        subtitle.text = subtitleText.Replace("{difficulty}", offer.Difficulty);
        outlaw.text = offer.Name.ToUpperInvariant();
        gang.text = offer.Gang.ToUpperInvariant();
        status.text = (kills == 0 ? objectiveText : progressText)
            .Replace("{kills}", kills.ToString()).Replace("{goal}", offer.GangSize.ToString());
        reward.text = rewardText.Replace("{coins}", offer.Reward.ToString());
        gameObject.SetActive(true);

        // Animate from a folded poster to the transforms and opacity authored in the scene.
        controls.blocksRaycasts = false;
        var folded = Vector3.Scale(poster.localScale, new Vector3(.86f, .025f, 1));
        _intro = DOTween.Sequence().SetUpdate(true)
            .Append(poster.DOScale(poster.localScale, .37f).From(folded).SetEase(Ease.OutBack))
            .Join(poster.DOLocalRotate(poster.localEulerAngles, .38f).From(poster.localEulerAngles + Vector3.back * 6))
            .Insert(.21f, portraitFrame.DOScale(portraitFrame.localScale, .29f).From(Vector3.zero).SetEase(Ease.OutBack))
            .Insert(.38f, details.DOFade(details.alpha, .24f).From(0f))
            .Insert(.49f, controls.DOFade(controls.alpha, .17f).From(0f))
            .OnComplete(() => controls.blocksRaycasts = true)
            .OnKill(() => _intro = null);
    }

    private void OnDisable() => _intro?.Complete();
}
