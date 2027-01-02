using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public sealed class WantedPanel : BountyDuelPanel
{
    [Header("Hunt intro")]
    public Button draw;

    internal void Show(BountyContract offer, Action onPosterLand)
    {
        ShowPoster(offer);
        intro = DOTween.Sequence().SetUpdate(true)
            .Append(poster.DOAnchorPos(poster.anchoredPosition, .37f)
                .From(poster.anchoredPosition + Vector2.up * 1410f).SetEase(Ease.OutBack))
            .InsertCallback(.18f, () =>
            {
                if (isActiveAndEnabled) onPosterLand();
            })
            .OnKill(() => intro = null);
    }
}
