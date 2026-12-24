using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class WantedPanel : BountyDuelPanel
{
    [Header("Hunt intro")]
    public TextMeshProUGUI objective;
    public string objectiveText = "BONUS   /   {objective} COINS";
    public Button draw;

    internal void Show(BountyContract offer)
    {
        objective.text = objectiveText.Replace("{objective}", offer.BonusLabel);
        ShowPoster(offer);
        intro = poster.DOAnchorPos(poster.anchoredPosition, .37f)
            .From(poster.anchoredPosition + Vector2.up * 1410f).SetEase(Ease.OutBack).SetUpdate(true)
            .OnKill(() => intro = null);
    }
}
