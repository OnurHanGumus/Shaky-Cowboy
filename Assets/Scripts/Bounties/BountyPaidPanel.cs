using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyPaidPanel : BountyDuelPanel
{
    [Header("Payout")]
    public RectTransform stamp;
    public TextMeshProUGUI total;
    public string totalText = "+{total} COINS";
    public Button board, weeklyChest;

    internal void Show(BountyContract offer, bool chestAvailable, Action onStampLand)
    {
        total.text = totalText.Replace("{total}", offer.Reward.ToString());
        board.gameObject.SetActive(!chestAvailable);
        weeklyChest.gameObject.SetActive(chestAvailable);
        ShowPoster(offer);
        intro = stamp.DOScale(stamp.localScale, .24f).From(stamp.localScale * 2.8f)
            .SetEase(Ease.InExpo).SetUpdate(true)
            .OnComplete(() =>
            {
                if (isActiveAndEnabled) onStampLand();
            })
            .OnKill(() => intro = null);
    }
}
