using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyPaidPanel : BountyDuelPanel
{
    [Header("Payout")]
    public RectTransform stamp;
    public TextMeshProUGUI total, details;
    public string totalText = "+{total} COINS";
    public string bonusText = "Includes +{bonus} bonus";
    public string baseText = "Base reward earned";
    public Button board, weeklyChest;

    internal void Show(BountyContract offer, int bonus, bool chestAvailable)
    {
        total.text = totalText.Replace("{total}", (offer.Reward + bonus).ToString());
        details.text = bonus > 0 ? bonusText.Replace("{bonus}", bonus.ToString()) : baseText;
        board.gameObject.SetActive(!chestAvailable);
        weeklyChest.gameObject.SetActive(chestAvailable);
        ShowPoster(offer);
        intro = stamp.DOScale(stamp.localScale, .24f).From(stamp.localScale * 2.8f)
            .SetEase(Ease.InExpo).SetUpdate(true).OnKill(() => intro = null);
    }
}
