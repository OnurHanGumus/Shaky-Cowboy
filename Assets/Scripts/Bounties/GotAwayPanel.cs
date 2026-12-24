using UnityEngine;
using UnityEngine.UI;

public sealed class GotAwayPanel : BountyDuelPanel
{
    [Header("Missed bounty")]
    public Button retry, board;

    internal void Show(BountyContract offer, bool canRetry)
    {
        retry.gameObject.SetActive(canRetry);
        ShowPoster(offer);
    }
}
