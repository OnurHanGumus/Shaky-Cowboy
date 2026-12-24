using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class BountyDuelPanel : MonoBehaviour
{
    [Header("Layout")]
    public RectTransform fit, poster;
    public RawImage portrait;
    public TextMeshProUGUI difficulty, outlaw, reward;
    [UnityEngine.Serialization.FormerlySerializedAs("hint")]
    public TextMeshProUGUI gang;

    [Header("Poster text")]
    public string difficultyText = "{difficulty}   /   DEAD OR ALIVE";
    public string rewardText = "{coins} COINS";

    protected Tween intro;

    protected void OnEnable() => OnRectTransformDimensionsChange();

    protected void OnRectTransformDimensionsChange()
    {
        if (!fit) return;
        var bounds = ((RectTransform)transform).rect;
        fit.localScale = Vector3.one * Mathf.Min(1, bounds.width / fit.sizeDelta.x, bounds.height / fit.sizeDelta.y);
    }

    // A fast Draw or restart can interrupt the animation. Restore the authored pose for reuse.
    protected void OnDisable()
    {
        intro?.Complete();
        intro = null;
    }

    internal void ShowBackdrop()
    {
        fit.gameObject.SetActive(false);
        gameObject.SetActive(true);
    }

    protected void ShowPoster(BountyContract offer)
    {
        portrait.texture = Resources.Load<Texture2D>("Bounties/Poster" + offer.Target);
        difficulty.text = difficultyText.Replace("{difficulty}", offer.Difficulty);
        outlaw.text = offer.Name.ToUpperInvariant();
        gang.text = offer.Gang.ToUpperInvariant();
        reward.text = rewardText.Replace("{coins}", offer.Reward.ToString());
        fit.gameObject.SetActive(true);
        gameObject.SetActive(true);
    }
}
